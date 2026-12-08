using Content.Server.Maps.NameGenerators;
using JetBrains.Annotations;
using Robust.Shared.Random;

namespace Content.Server._PV.Maps.NameGenerators;

[UsedImplicitly]
public sealed partial class PVKoryfiStationNameGenerator : StationNameGenerator
{
    public override string FormatName(string input)
    {
        var random = IoCManager.Resolve<IRobustRandom>();
        return string.Format(input, random.Next(0, 1000).ToString("D3"));
    }
}
