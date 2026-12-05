using Microsoft.Xna.Framework;
using System;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static Math_Helper;

namespace elemio;

internal static class Float_Methods_Extension {

    // Make it so when you inverse a slope calculated from two points,
    //   it converts 0 to infinity and vice versa safely before inversing
    //   the slope itself
    internal static float InverseNormalizedSlope(this float normalized_slope) {
        if (normalized_slope == 0f) {
            return float.PositiveInfinity;
        }
        else if (float.IsInfinity(normalized_slope)) {
            return 0f;
        }
        else {
            return -1f / normalized_slope; // Inverse
        }
    }

    // For type conversions
    internal static Vector2 ToVector2(this float f) => new(f, f);

    internal static Coords2 ProjectAlphaToCoords2(
        this float alpha,
        Vector2Line_Struct.Vector2Line v2l) =>
        v2l.A.V2.Lerp(alpha, v2l.B.V2).ToCoords2(v2l.Coord_Space);

    // rads = degs * π/180
    internal static float DegsToRads(this float degs) => degs * PI_Over_180;

    // degs ∈ [0, 360)
    internal static float WrapDegs(this float degs) => ((degs % 360f) + 360f) % 360f;

    // degs = rads * 180/π
    internal static float RadsToDegs(this float rads) => rads * PI_Over_180_Inverse;

    // rads ∈ [0, 2π)
    internal static float WrapRads(this float rads) => ((rads % PI2) + PI2) % PI2;

    internal static Direction2 RadsToDirection(this float rads) =>
        new(rads, AngleType.Radian);

    internal static Direction2 DegsToDirection(this float degs) =>
        new(degs, AngleType.Degree);

}
