using Content.Shared._Starlight.Traits.Effects;
using Robust.Shared.Prototypes;

namespace Content.Shared._PV.Traits;

/// <summary>
/// Replaces a specific organ at character spawn, preserving the organ's normal removal behavior.
/// </summary>
public sealed partial class ReplaceOrganEffect : BaseTraitEffect
{
    [DataField(required: true)]
    public string Original = string.Empty;

    [DataField(required: true)]
    public EntProtoId Replacement = string.Empty;

    [DataField(required: true)]
    public string Slot = string.Empty;

    public override void Apply(TraitEffectContext ctx)
    {
        // Applied by the server trait system.
    }
}
