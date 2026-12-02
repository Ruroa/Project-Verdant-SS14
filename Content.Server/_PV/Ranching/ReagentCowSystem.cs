using System.Linq;
using Content.Shared._PV.Ranching;
using Content.Shared.Animals;
using Content.Shared.Chemistry.EntitySystems;

namespace Content.Server._PV.Ranching;

/// <summary>
/// Udder reagent visuals
/// </summary>
public sealed class ReagentCowSystem : EntitySystem
{
    public override void Initialize()
    {
        SubscribeLocalEvent<ReagentCowComponent, SolutionChangedEvent>(OnSolutionChanged);
    }

    private void OnSolutionChanged(Entity<ReagentCowComponent> ent, ref SolutionChangedEvent args)
    {
        if (!TryComp<UdderComponent>(ent, out var udder) ||
            args.Solution.Comp.Id != udder.SolutionName ||
            args.Solution.Comp.Solution.Contents.Count == 0)
            return;

        var dominant = args.Solution.Comp.Solution.Contents.MaxBy(entry => entry.Quantity);
        if (dominant.Reagent.Prototype == ent.Comp.Reagent.Id)
            return;

        ent.Comp.Reagent = dominant.Reagent.Prototype;
        Dirty(ent);
    }
}
