using Content.Shared._Starlight.Medical.Body.Systems;
using Content.Shared._Starlight.Traits.Effects;
using Content.Shared.Body.Components;
using Robust.Shared.Maths;

namespace Content.Shared._PV.Traits;

/// <summary>
/// Changes the visual color of a character's blood while preserving its chemistry.
/// </summary>
public sealed partial class SetBloodColorEffect : BaseTraitEffect
{
    [DataField(required: true)]
    public Color BloodColor;

    public override void Apply(TraitEffectContext ctx)
    {
        if (!ctx.EntMan.TryGetComponent(ctx.Player, out BloodstreamComponent? bloodstream) ||
            !ctx.EntMan.EntitySysManager.TryGetEntitySystem(out SharedBloodstreamSystem? bloodSystem))
            return;

        bloodSystem.SetBloodReagentColor((ctx.Player, bloodstream), BloodColor);
    }
}
