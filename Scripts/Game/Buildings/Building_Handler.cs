using System;
using System.Collections.Generic;

namespace elemio;

internal static class Building_Handler {

    private static List<Building> _Buildings;
    private static bool _Initialized;

    internal static List<Building> Buildings {
        get {
            if (!_Initialized)
                throw new InvalidOperationException(
                    "Building_Handler must be initialized before accessing buildings."
                );

            return _Buildings;
        }
    }

    internal static void Initialize(IEnumerable<Building> buildings) {
        ArgumentNullException.ThrowIfNull(buildings);

        if (_Initialized)
            throw new InvalidOperationException(
                "Building_Handler cannot be initialized more than once."
            );

        List<Building> initialized_buildings = [];
        HashSet<(int X, int Y)> occupied_tiles = [];

        foreach (Building building in buildings) {
            ArgumentNullException.ThrowIfNull(building);

            if (!occupied_tiles.Add((building.Tile.X, building.Tile.Y)))
                throw new InvalidOperationException(
                    $"Buildings cannot overlap at tile ({building.Tile.X}, {building.Tile.Y})."
                );

            initialized_buildings.Add(building);
        }

        _Buildings = initialized_buildings;
        _Initialized = true;
    }

    internal static bool HasBuildingAt(Coord_Structs.CoordsTile tile) {
        foreach (Building building in Buildings) {
            if (building.Tile.X == tile.X && building.Tile.Y == tile.Y)
                return true;
        }

        return false;
    }

    internal static void Uninitialize() {
        if (!_Initialized)
            throw new InvalidOperationException(
                "Building_Handler cannot be uninitialized before initialization."
            );

        _Buildings.Clear();
        _Buildings = null;
        _Initialized = false;
    }

}
