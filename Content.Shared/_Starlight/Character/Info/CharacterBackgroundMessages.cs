using Robust.Shared.Serialization;

namespace Content.Shared._Starlight.Character.Info;

[Serializable, NetSerializable]
public sealed class RequestCharacterBackgroundEvent(NetEntity target) : EntityEventArgs
{
    public readonly NetEntity Target = target;
}

[Serializable, NetSerializable]
public sealed class CharacterBackgroundEvent(NetEntity target, string name, string description) : EntityEventArgs
{
    public readonly NetEntity Target = target;
    public readonly string Name = name;
    public readonly string Description = description;
}
