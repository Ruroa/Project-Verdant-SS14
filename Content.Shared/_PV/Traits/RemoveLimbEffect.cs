using Content.Shared._Starlight.Medical.Body.Part;
using Content.Shared._Starlight.Traits.Effects;

namespace Content.Shared._PV.Traits;

/// <summary>
/// Removes a specified limb when the trait is applied at spawn.
/// </summary>
public sealed partial class RemoveLimbEffect : BaseTraitEffect
{
    [DataField(required: true)]
    public BodyPartType PartType;

    [DataField(required: true)]
    public BodyPartSymmetry Symmetry;

    // Applied by the server's TraitSystem through the limb system.
    public override void Apply(TraitEffectContext ctx) { }
}
