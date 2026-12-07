namespace elemio;

internal static partial class Direction_Struct {
    internal static Direction2 Plus(this Direction2 a, Direction2 b) =>
        new(a.Theta + b.Theta);

    internal static Direction2 RotateToD2(this Direction2 _, Direction2 direction_new) =>
        direction_new;

    internal static Direction2 RotateToRads(this Direction2 direction, float theta_new) =>
        RotateToD2(direction, new Direction2(theta_new, AngleType.Radian));

    internal static Direction2 RotateToDegs(this Direction2 direction, float degs_new) =>
        RotateToD2(direction, new Direction2(degs_new, AngleType.Degree));

    internal static Direction2 RotateByD2(this Direction2 direction, Direction2 direction_offset) =>
        Plus(direction, direction_offset);

    internal static Direction2 RotateByRads(this Direction2 direction, float rads_offset) =>
        RotateByD2(direction, new Direction2(rads_offset, AngleType.Radian));

    internal static Direction2 RotateByDegs(this Direction2 direction, float degs_offset) =>
        RotateByD2(direction, new Direction2(degs_offset, AngleType.Degree));

    internal static Direction2 Perpendicular(this Direction2 d) =>
        RotateByRads(d, Math_Helper.PI_Over_2);
}
