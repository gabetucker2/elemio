using static elemio.Team_Structs;

namespace elemio;

internal sealed class Checkpoint : Building {

    internal Checkpoint(
        Coord_Structs.CoordsTile tile,
        Team team)
        : base(BuildingType.Checkpoint, tile, team) { }

}
