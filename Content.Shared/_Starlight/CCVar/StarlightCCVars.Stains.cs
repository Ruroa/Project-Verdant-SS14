using Robust.Shared.Configuration;

namespace Content.Shared._Starlight.CCVar;

public sealed partial class StarlightCCVars
{
    /// <summary>
    /// Enables clothing/item stains accumulating when exposed to spilled solutions.
    /// This is server-controlled and replicated so shared prediction follows the server setting.
    /// </summary>
    public static readonly CVarDef<bool> ClothingStainsEnabled =
        CVarDef.Create("stains.clothing_enabled", true, CVar.SERVER | CVar.REPLICATED | CVar.ARCHIVE);
}
