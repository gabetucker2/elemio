using Microsoft.Xna.Framework;

using static elemio.Direction_Struct;
using static elemio.Element_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal sealed class Checkpoint : Building {

    internal Checkpoint(
        Coord_Structs.CoordsTile tile,
        Team team,
        ElementResources resources = null,
        Vector2? resource_location_ratio = null,
        Direction2? direction = null)
        : base(
            BuildingType.Checkpoint,
            tile,
            team,
            resources,
            resource_location_ratio,
            direction
        ) { }

}
