namespace Content.Server._Starlight.Character;

/// <summary>
/// Server-only roleplay information. Never replicated as entity state.
/// </summary>
[RegisterComponent]
public sealed partial class CharacterBackgroundComponent : Component
{
    public string Name = string.Empty;
    public string Description = string.Empty;
}
