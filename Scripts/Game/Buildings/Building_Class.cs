using System;

using static elemio.Coord_Structs;
using static elemio.Icon_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal abstract class Building : IBuilding {

    internal BuildingType Building_Type; // inherit team, team inherits iconpack and color
    internal CoordsTile Tile;
    internal Icon Icon;

    protected Building(
        BuildingType __Building_Type,
        CoordsTile __Tile,
        Team __Team) {

        Tile = __Tile;
        Building_Type = __Building_Type;

        IconData icon_data = Building_Type switch {
            BuildingType.Village => __Team.Icon_Pack_Data.Village,
            BuildingType.Checkpoint => __Team.Icon_Pack_Data.Checkpoint,
            BuildingType.City => __Team.Icon_Pack_Data.City,
            _ => throw new Exception(),
        };

        Icon = new(icon_data, __Team);
    }

    BuildingType IBuilding.Building_Type => Building_Type;
    CoordsTile IBuilding.Tile => Tile;
    Icon IBuilding.Icon => Icon;

}
