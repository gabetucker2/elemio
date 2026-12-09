using static elemio.Element_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal sealed class City : Building {

    internal City(
        Coord_Structs.CoordsTile tile,
        Team team,
        ElementResources resources = null)
        : base(BuildingType.City, tile, team, resources) { }

}
