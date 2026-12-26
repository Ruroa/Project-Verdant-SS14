using System.Linq;
using Content.Client._PV.Voice;
using Content.Shared._Starlight.TextToSpeech;

namespace Content.Client._Starlight.Lobby.UI;

public sealed partial class HumanoidProfileEditor
{
    private const int CharacterVoice = 0;
    private const int SiliconVoice = 1;

    private List<VoicePrototype> _voices = [];
    private VoicePicker _voicePicker = default!;

    private List<VoicePrototype> _siliconVoices = [];
    private VoicePicker _siliconVoicePicker = default!;

    private void InitializeVoiceSelectors()
    {
        _voices = [.. _prototypeManager
            .EnumeratePrototypes<VoicePrototype>()
            .Where(voice => !voice.Silicon && voice.BarkSounds.Count > 0)];

        _voicePicker = new VoicePicker(_voices, _prototypeManager);
        _voicePicker.OnVoiceSelected += voice =>
        {
            Profile = Profile?.WithVoice(voice.ID);
            IsDirty = true;
            UpdateCurrentVoiceLabel();
        };
        _voicePicker.OnPreviewRequested += PreviewVoice;

        _siliconVoices = [.. _prototypeManager
            .EnumeratePrototypes<VoicePrototype>()
            .Where(voice => voice.Silicon && voice.BarkSounds.Count > 0)];

        _siliconVoicePicker = new VoicePicker(_siliconVoices, _prototypeManager) { Visible = false };
        _siliconVoicePicker.OnVoiceSelected += voice =>
        {
            Profile = Profile?.WithSiliconVoice(voice.ID);
            IsDirty = true;
            UpdateCurrentVoiceLabel();
        };
        _siliconVoicePicker.OnPreviewRequested += PreviewVoice;

        VoicePickerSlot.AddChild(_voicePicker);
        VoicePickerSlot.AddChild(_siliconVoicePicker);

        VoiceKindButton.AddItem(Loc.GetString("voice-selector-kind-character"), CharacterVoice);
        VoiceKindButton.AddItem(Loc.GetString("voice-selector-kind-silicon"), SiliconVoice);
        VoiceKindButton.SelectId(CharacterVoice);
        VoiceKindButton.Visible = _siliconVoices.Count > 0;
        VoiceKindButton.OnItemSelected += args =>
        {
            _voicePicker.Visible = args.Id == CharacterVoice;
            _siliconVoicePicker.Visible = args.Id == SiliconVoice;
            UpdateCurrentVoiceLabel();
        };
    }

    private void PreviewVoice(VoicePrototype voice)
        => _entManager.System<PVBarkSystem>().Preview(voice);

    private void UpdateCurrentVoiceLabel()
    {
        var silicon = VoiceKindButton.SelectedId == SiliconVoice;
        var id = silicon ? Profile?.SiliconVoice : Profile?.Voice;
        var voice = (silicon ? _siliconVoices : _voices).FirstOrDefault(v => v.ID == id);
        CurrentVoiceLabel.Text = voice == null
            ? string.Empty
            : Loc.GetString("voice-selector-current-voice", ("voice", Loc.GetString(voice.Name)));
    }

    private void UpdateVoicesControls()
    {
        if (Profile is null)
            return;

        if (!_voices.Any(v => v.ID == Profile.Voice) && _voices.Count > 0)
            Profile.Voice = _voices.FirstOrDefault(v => v.ID == "PVBarkAlto")?.ID ?? _voices[0].ID;

        _voicePicker.Select(Profile.Voice);
        UpdateCurrentVoiceLabel();
    }

    private void UpdateSiliconVoicesControls()
    {
        if (Profile is null)
            return;

        if (!_siliconVoices.Any(v => v.ID == Profile.SiliconVoice) && _siliconVoices.Count > 0)
            Profile.SiliconVoice = _siliconVoices.FirstOrDefault(v => v.ID == "PVBarkBorg")?.ID ?? _siliconVoices[0].ID;

        _siliconVoicePicker.Select(Profile.SiliconVoice);
        UpdateCurrentVoiceLabel();
    }
}
