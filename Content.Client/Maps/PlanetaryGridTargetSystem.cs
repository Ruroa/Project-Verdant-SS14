using System;
using Content.Client.Mapping;
using Content.Shared.Station.Components;
using Robust.Client.Placement;
using Robust.Client.Placement.Modes;
using Robust.Shared.Enums;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;

namespace Content.Client.Maps;

public sealed partial class PlanetaryGridTargetSystem : EntitySystem
{
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    private PlacementSystem _placement => EntityManager.System<PlacementSystem>();

    public bool IgnoreMapRootGrid { get; set; }
    public event Action<bool>? IgnoreMapRootGridChanged;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        UpdateTilePlacementTarget();
    }

    private void UpdateTilePlacementTarget()
    {
        if (_placement.CurrentPermission is not { IsTile: true } current)
            return;

        var targetOption = IgnoreMapRootGrid
            ? nameof(AlignPVStationGrid)
            : nameof(AlignTileAny);

        if (current.PlacementOption == targetOption)
            return;

        _placement.BeginPlacing(new PlacementInformation
        {
            PlacementOption = targetOption,
            TileType = current.TileType,
            Range = current.Range,
            IsTile = true,
        });
    }

    public void SetIgnoreMapRootGrid(bool ignoreRoot)
    {
        if (IgnoreMapRootGrid == ignoreRoot)
            return;

        IgnoreMapRootGrid = ignoreRoot;
        IgnoreMapRootGridChanged?.Invoke(ignoreRoot);
        UpdateTilePlacementTarget();
    }

    public bool TryGetStationGridCoordinates(EntityCoordinates coordinates, out EntityCoordinates stationCoordinates)
    {
        stationCoordinates = default;
        var mapCoordinates = _transform.ToMapCoordinates(coordinates);
        var mapId = _transform.GetMapId(coordinates);
        var mapUid = _map.GetMapOrInvalid(mapId);
        EntityCoordinates? fallback = null;

        foreach (var grid in _map.GetAllGrids(mapId))
        {
            if (grid.Owner == mapUid)
                continue;

            var localPosition = _map.WorldToLocal(grid.Owner, grid.Comp, mapCoordinates.Position);
            // Include empty grid cells.
            if (!grid.Comp.LocalAABB.Contains(localPosition))
                continue;

            var candidate = new EntityCoordinates(grid.Owner, localPosition);
            if (HasComp<StationMemberComponent>(grid.Owner))
            {
                stationCoordinates = candidate;
                return true;
            }

            fallback ??= candidate;
        }

        if (fallback is not { } fallbackCoordinates)
            return false;

        stationCoordinates = fallbackCoordinates;
        return true;
    }

    public bool TryGetStationGridTile(EntityCoordinates coordinates, out EntityUid gridUid, out TileRef tile)
    {
        gridUid = EntityUid.Invalid;
        tile = default;

        if (!TryGetStationGridCoordinates(coordinates, out var stationCoordinates) ||
            !TryComp<MapGridComponent>(stationCoordinates.EntityId, out var grid))
            return false;

        gridUid = stationCoordinates.EntityId;
        tile = _map.GetTileRef(gridUid, grid, stationCoordinates);
        return true;
    }
}
