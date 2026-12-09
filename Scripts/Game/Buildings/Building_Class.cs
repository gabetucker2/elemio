using System;

using static elemio.Coord_Structs;
using static elemio.Icon_Structs;
using static elemio.Team_Structs;
using static elemio.Element_Structs;

namespace elemio;

internal abstract class Building : IBuilding {

    internal BuildingType Building_Type; // inherit team, team inherits iconpack and color
    internal CoordsTile Tile;
    internal ElementResources Resources;
    internal Icon Icon;

    protected Building(
        BuildingType __Building_Type,
        CoordsTile __Tile,
        Team __Team,
        ElementResources __Element_Resources = null) {

        Tile = __Tile;
        Building_Type = __Building_Type;

        Resources = __Element_Resources ?? new ElementResources();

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
    ElementResources IBuilding.Resources => Resources;
    Icon IBuilding.Icon => Icon;

}
