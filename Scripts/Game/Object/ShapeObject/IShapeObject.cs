using static elemio.Coord_Structs;
using static elemio.Direction_Struct;

namespace elemio;

internal interface IShapeObject {
    Coords2 Center { get; }
    Direction2 Direction { get; }
    CoordSpace Coord_Space { get; }
}
