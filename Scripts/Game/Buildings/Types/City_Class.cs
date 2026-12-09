using static elemio.Team_Structs;

namespace elemio;

internal sealed class City : Building {

    internal City(
        Coord_Structs.CoordsTile tile,
        Team team)
        : base(BuildingType.City, tile, team) { }

}
