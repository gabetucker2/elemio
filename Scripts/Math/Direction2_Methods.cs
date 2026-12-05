using static elemio.Coord_Structs;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Direction_Struct {
    internal static Direction2 Plus(this Direction2 a, Direction2 b) =>
        new(a.Theta + b.Theta);

    internal static Direction2 RotateBy(this Direction2 a, Direction2 b) =>
        Plus(a, b);

    internal static Direction2 RotateBy(this Direction2 a, float theta) =>
        new(a.Theta + theta);

    internal static Direction2 RotateTo(this Direction2 _, float theta) =>
        new(theta);

    internal static Direction2 Perpendicular(this Direction2 d) =>
        new(d.Theta + Math_Helper.PI_Over_2);
}
