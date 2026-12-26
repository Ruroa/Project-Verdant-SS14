using Content.Shared._PV.Voice;
using Content.Shared._Starlight.TextToSpeech;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._PV.Voice;

public sealed partial class PVBarkSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private SharedAudioSystem _audio = default!;

    private readonly List<ActiveBark> _active = new();

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<PVBarkEvent>(OnBark);
    }

    public void Preview(VoicePrototype voice)
    {
        Start(voice, null, 18, Random.Shared.Next(), 0, false, false, 1f);
    }

    private void OnBark(PVBarkEvent ev)
    {
        if (!_prototypes.TryIndex<VoicePrototype>(ev.VoiceId, out var voice))
            return;

        EntityUid? source = ev.Source is { } net ? GetEntity(net) : null;
        if (source.HasValue && TerminatingOrDeleted(source.Value))
            return;

        Start(voice, source, ev.Length, ev.Seed, ev.Ending, ev.Whisper, ev.Loud, ev.Volume);
    }

    private void Start(VoicePrototype voice, EntityUid? source, int length, int seed,
        int ending, bool whisper, bool loud, float volumeScale)
    {
        if (voice.BarkSounds.Count == 0 || length <= 0 || voice.BarkFrequency <= 0)
            return;

        var interval = 0.08f / voice.BarkFrequency;
        var count = Math.Max(1, (int) (Math.Min(length, 50) * 0.05f / interval));
        var gain = voice.BarkVolume * Math.Max(0.01f, volumeScale) * (whisper ? 0.25f : 1f);
        var volume = SharedAudioSystem.GainToVolume(Math.Max(0.01f, gain)) + (loud ? 5f : 0f);
        _active.Add(new ActiveBark(voice, source, new Random(seed), ending, count, interval,
            volume, _timing.CurTime));
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        for (var i = _active.Count - 1; i >= 0; i--)
        {
            var bark = _active[i];
            if (bark.Source is { } source && TerminatingOrDeleted(source))
            {
                _active.RemoveAt(i);
                continue;
            }

            if (bark.Next > _timing.CurTime)
                continue;

            var sounds = bark.Voice.BarkSounds;
            // Three-sample voices use their question and exclamation recordings at the end.
            var index = sounds.Count == 3
                ? (bark.Remaining == 1 && bark.Ending is 1 or 2 ? bark.Ending : 0)
                : bark.Random.Next(sounds.Count);
            var sound = _audio.ResolveSound(new SoundPathSpecifier(sounds[index]));
            var pitch = bark.Voice.BarkMinPitch + (float) bark.Random.NextDouble()
                * (bark.Voice.BarkMaxPitch - bark.Voice.BarkMinPitch);
            var parameters = AudioParams.Default.WithPitchScale(pitch).WithVolume(bark.Volume);
            if (bark.Source is { } uid)
                _audio.PlayEntity(sound, Filter.Local(), uid, false, parameters);
            else
                _audio.PlayGlobal(sound, Filter.Local(), false, parameters);

            bark.Remaining--;
            bark.Next += TimeSpan.FromSeconds(bark.Interval);
            if (bark.Remaining <= 0)
                _active.RemoveAt(i);
        }
    }

    private sealed class ActiveBark(VoicePrototype voice, EntityUid? source, Random random,
        int ending, int remaining, float interval, float volume, TimeSpan next)
    {
        public readonly VoicePrototype Voice = voice;
        public readonly EntityUid? Source = source;
        public readonly Random Random = random;
        public readonly int Ending = ending;
        public readonly float Interval = interval;
        public readonly float Volume = volume;
        public int Remaining = remaining;
        public TimeSpan Next = next;
    }
}
