using System.Collections.Generic;
using Content.Shared.Humanoid;
using Robust.Shared.Prototypes;

namespace Content.Shared._Starlight.TextToSpeech;
/// <summary>
/// Prototype represent TTS voices
/// </summary>
[Prototype]
public sealed partial class VoicePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField("voice")]
    public int Voice { get; private set; }

    [DataField("name")]
    public string Name { get; private set; } = string.Empty;

    [DataField("sex", required: true)]
    public Sex Sex { get; private set; } = default!;

    [DataField("silicon")]
    public bool Silicon { get; private set; } = false;

    [DataField]
    public string? Copyright { get; private set; }

    [DataField]
    public string? License { get; private set; }

    [DataField]
    public VoicePitch? Pitch { get; private set; } = null;

    // Short audio samples used for character speech and editor previews.
    [DataField]
    public List<string> BarkSounds { get; private set; } = new();

    [DataField]
    public float BarkVolume { get; private set; } = 1f;

    [DataField]
    public float BarkFrequency { get; private set; } = 0.5f;

    [DataField]
    public float BarkMinPitch { get; private set; } = 0.9f;

    [DataField]
    public float BarkMaxPitch { get; private set; } = 1.1f;

    [DataField]
    public List<ProtoId<VoiceTagPrototype>> Tags { get; private set; } = new();
}

public enum VoicePitch : byte
{
    Low,
    Medium,
    High
}

