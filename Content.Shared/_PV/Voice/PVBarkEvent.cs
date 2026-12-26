using Robust.Shared.Serialization;

namespace Content.Shared._PV.Voice;

[Serializable, NetSerializable]
public sealed class PVBarkEvent : EntityEventArgs
{
    public string VoiceId { get; set; } = string.Empty;
    public NetEntity? Source { get; set; }
    public int Length { get; set; }
    public int Seed { get; set; }
    public int Ending { get; set; }
    public float Volume { get; set; } = 1f;
    public bool Whisper { get; set; }
    public bool Loud { get; set; }
}
