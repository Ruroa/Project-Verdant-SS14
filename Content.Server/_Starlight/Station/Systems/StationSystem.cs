// ReSharper disable CheckNamespace

using Content.Shared.Station.Components;

namespace Content.Server.Station.Systems;

public sealed partial class StationSystem
{
    public bool IsEntityOnStation(EntityUid uid, EntityUid? station, StationDataComponent? component = null)
    {
        if (station is null) return false;

        if (!Resolve(station.Value, ref component))
            return false;

        var grid = Transform(uid).GridUid;
        return grid is not null && component.Grids.Contains(grid.Value);
    }

}
