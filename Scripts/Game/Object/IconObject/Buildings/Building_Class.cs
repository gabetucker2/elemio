using System;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Element_Structs;
using static elemio.Icon_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal abstract class Building : IconObject, IBuilding {
    internal BuildingType Building_Type { get; }
    internal ElementResources Resources { get; }

    protected Building(
        BuildingType building_type,
        CoordsTile tile,
        Team team,
        ElementResources resources = null,
        Vector2? resource_location_ratio = null,
        Direction2? direction = null)
        : base(
            tile,
            team,
            GetIconData(building_type, team),
            Client_Settings.building_float_radius,
            Client_Settings.building_float_speed,
            resource_location_ratio,
            direction
        ) {

        Building_Type = building_type;
        Resources = resources ?? new ElementResources();
    }

    private static IconData GetIconData(
        BuildingType building_type,
        Team team) =>
        building_type switch {
            BuildingType.Village => team.Icon_Pack_Data.Village,
            BuildingType.Checkpoint => team.Icon_Pack_Data.Checkpoint,
            BuildingType.City => team.Icon_Pack_Data.City,
            _ => throw new ArgumentOutOfRangeException(nameof(building_type))
        };

    BuildingType IBuilding.Building_Type => Building_Type;
    CoordsTile IBuilding.Tile => Tile;
    ElementResources IBuilding.Resources => Resources;
    Icon IBuilding.Icon => Icon;
}
