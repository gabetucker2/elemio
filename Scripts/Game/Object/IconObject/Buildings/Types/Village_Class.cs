using static elemio.Element_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal sealed class Village : Building {

    internal Village(
        Coord_Structs.CoordsTile tile,
        Team team,
        ElementResources resources = null)
        : base(BuildingType.Village, tile, team, resources) { }

}
