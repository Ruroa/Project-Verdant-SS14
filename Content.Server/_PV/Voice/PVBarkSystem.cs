using System.Diagnostics.CodeAnalysis;
using Content.Server._Starlight.Language;
using Content.Server._Starlight.TextToSpeech;
using Content.Shared._Starlight.Language;
using Content.Shared._PV.Voice;
using Content.Shared._Starlight.TextToSpeech;
using Content.Shared.Chat;
using Content.Shared.Humanoid;
using Content.Shared.Mind;
using Content.Shared.Mind.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._PV.Voice;

public sealed partial class PVBarkSystem : EntitySystem
{
    private static readonly ProtoId<VoicePrototype> DefaultBark = "PVBarkAlto";

    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private SharedTransformSystem _xforms = default!;
    [Dependency] private LanguageSystem _language = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<TextToSpeechComponent, EntitySpokeEvent>(OnSpoke);
        SubscribeLocalEvent<RadioSpokeEvent>(OnRadio);
    }

    public bool TryGetVoice(EntityUid uid, [NotNullWhen(true)] out VoicePrototype? voice)
    {
        voice = null;
        if (!Exists(uid))
            return false;

        var humanoid = HasComp<HumanoidAppearanceComponent>(uid);
        if (TryComp<TextToSpeechComponent>(uid, out var speech)
            && speech.VoicePrototypeId is { } id
            && _prototypes.TryIndex(id, out VoicePrototype? selected)
            && selected.BarkSounds.Count > 0)
        {
            voice = selected;
            return true;
        }

        if (TryComp<MindContainerComponent>(uid, out var container)
            && container.HasMind && TryComp<MindComponent>(container.Mind, out var mind))
        {
            var idFromMind = humanoid ? mind.Voice : mind.SiliconVoice;
            if (idFromMind != null && _prototypes.TryIndex(idFromMind, out VoicePrototype? selectedMind)
                && selectedMind.BarkSounds.Count > 0)
            {
                voice = selectedMind;
                return true;
            }
        }

        // Old saved humanoid profiles still contain a TTS voice ID.
        if (humanoid && HasComp<TextToSpeechComponent>(uid)
            && _prototypes.TryIndex(DefaultBark, out VoicePrototype? fallback))
        {
            voice = fallback;
            return true;
        }

        return false;
    }

    private void OnSpoke(EntityUid uid, TextToSpeechComponent component, EntitySpokeEvent args)
    {
        if (!args.Language.Speech.RequireSpeech || !TryGetVoice(args.Source, out var voice))
            return;

        var filter = args.IsWhisper
            ? Filter.Empty().AddInRange(_xforms.GetMapCoordinates(Comp<TransformComponent>(uid)),
                SharedChatSystem.WhisperClearRange)
            : Filter.Pvs(uid, 1f);
        filter.RemoveWhere(x => x.AttachedEntity.HasValue && x.AttachedEntity != uid
            && !_language.CanUnderstand(x.AttachedEntity.Value, args.Language.ID));

        SendBark(voice, args.Message.Text, filter, uid, args.IsWhisper);
    }

    private void OnRadio(RadioSpokeEvent args)
    {
        if (args.SuppressTTS || !TryGetVoice(args.Source, out var voice))
            return;

        var filter = Filter.Entities(args.Receivers)
            .RemoveWhere(x => x.AttachedEntity.HasValue && x.AttachedEntity != args.Source
                && !_language.CanUnderstand(x.AttachedEntity.Value, args.Language.ID, false));
        SendBark(voice, args.Message.Text, filter, null, false);
    }

    public bool PlayAtSpeakers(EntityUid source, string message, LanguagePrototype language,
        IReadOnlyList<(EntityUid Speaker, Filter Listeners, float Volume)> groups)
    {
        if (!TryGetVoice(source, out var voice))
            return false;

        foreach (var (speaker, listeners, volume) in groups)
        {
            var filter = listeners.RemoveWhere(x => x.AttachedEntity.HasValue
                && x.AttachedEntity != source
                && !_language.CanUnderstand(x.AttachedEntity.Value, language.ID));
            SendBark(voice, message, filter, speaker, false, volume);
        }

        return true;
    }

    private void SendBark(VoicePrototype voice, string message, Filter filter, EntityUid? source, bool whisper, float volume = 1f)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        var ending = message[^1] == '?' ? 1 : message[^1] == '!' ? 2 : 0;
        var upper = 0;
        foreach (var c in message)
            if (char.IsUpper(c))
                upper++;

        RaiseNetworkEvent(new PVBarkEvent
        {
            VoiceId = voice.ID,
            Source = source.HasValue ? GetNetEntity(source.Value) : null,
            Length = Math.Min(message.Length, 50),
            Seed = Random.Shared.Next(),
            Ending = ending,
            Whisper = whisper,
            Volume = volume,
            Loud = upper > message.Length / 2 || message.EndsWith("!!"),
        }, filter, false);
    }
}
