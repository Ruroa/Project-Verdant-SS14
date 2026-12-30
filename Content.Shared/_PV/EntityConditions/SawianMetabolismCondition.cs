using Content.Shared._PV.Traits;
using Content.Shared.EntityConditions;
using Robust.Shared.Prototypes;

namespace Content.Shared._PV.EntityConditions;

/// <summary>Checks whether the entity has Sawian high metabolism.</summary>
public sealed partial class SawianMetabolismCondition : EntityConditionBase<SawianMetabolismCondition>
{
    public override string EntityConditionGuidebookText(IPrototypeManager prototype)
        => Loc.GetString(Inverted
            ? "entity-condition-guidebook-not-sawian-metabolism"
            : "entity-condition-guidebook-sawian-metabolism");
}

public sealed partial class SawianMetabolismConditionSystem : EntityConditionSystem<PVSawianMetabolismComponent, SawianMetabolismCondition>
{
    protected override void Condition(Entity<PVSawianMetabolismComponent> entity,
        ref EntityConditionEvent<SawianMetabolismCondition> args)
    {
        args.Result = true;
    }
}
