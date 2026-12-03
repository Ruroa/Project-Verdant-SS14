namespace Content.Shared.Chemistry.Reagent;

public sealed partial class ReagentPrototype
{
    /// <summary>How readily this reagent burns and how strongly it contributes to a fire.</summary>
    [DataField]
    public int Flammability;

    /// <summary>Whether this reagent can burn without oxygen from the surrounding atmosphere.</summary>
    [DataField]
    public bool SelfOxidizing;
}
