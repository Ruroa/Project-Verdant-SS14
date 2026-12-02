using System.Numerics;
using Content.Shared.FixedPoint;

// ReSharper disable once CheckNamespace
namespace Content.Shared.Revenant.Components;

// Starlight: datafields for the Starlight-only revenant abilities. Kept out of the
// upstream RevenantComponent.cs so that file carries no Starlight diff.
public sealed partial class RevenantComponent
{
    #region Misfire Ability
    /// <summary>
    /// The amount of essence that is needed to use the ability.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite), DataField("misfireCost")]
    public FixedPoint2 misfireCost = 10;

    /// <summary>
    /// The status effects applied after the ability
    /// the first float corresponds to amount of time the entity is stunned.
    /// the second corresponds to the amount of time the entity is made solid.
    /// </summary>
    [DataField("MisfireDebuffs")]
    public Vector2 MisfireDebuffs = new(1, 5);

    /// <summary>
    /// How close to the gun the entity has to be in order to be targeted.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite), DataField("misfireTargetRadius")]
    public float MisfireTargetRadius = 14f;

    #endregion

}
