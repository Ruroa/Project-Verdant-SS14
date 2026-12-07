namespace Content.Server.Shuttles.Components;

/// <summary>
/// Sets a shuttle's orientation while it travels through FTL.
/// </summary>
[RegisterComponent]
public sealed partial class FTLTravelOrientationComponent : Component
{
    [DataField(required: true)]
    public Angle Rotation = Angle.Zero;
}
