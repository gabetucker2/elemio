using static elemio.Team_Structs;

namespace elemio;

internal sealed class Village : Building {

    internal Village(
        Coord_Structs.CoordsTile tile,
        Team team)
        : base(BuildingType.Village, tile, team) { }

}
