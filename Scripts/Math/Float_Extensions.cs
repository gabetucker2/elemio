using Microsoft.Xna.Framework;
using System;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Float_Extensions {

    // Make it so when calculating a scalar from two points, it has fallbacks
    //   for when the points share X/Y values which would normally cause issues
    internal static float GetNormalizedSlope(Vector2 p1, Vector2 p2) {
        if (p1.X == p2.X) {
            return float.PositiveInfinity;
        }
        else if (p1.Y == p2.Y) {
            return 0f;
        }
        else {
            return (p2.Y - p1.Y) / (p2.X - p1.X);
        }
    }

    // Make it so when you inverse a slope calculated from two points,
    //   it converts 0 to infinity and vice versa safely before inversing
    //   the slope itself.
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

    // Do both from two points
    internal static float GetInverseNormalizedSlope(Vector2 p1, Vector2 p2) =>
        GetNormalizedSlope(p1, p2).InverseNormalizedSlope();

    // 0 == p1, 1 == p2; outside is outside either of the two
    internal static float Lerp(float scalar, float f1, float f2) =>
        f1 + ((f2 - f1) * scalar);

    // For handling coords
    internal static float GetRespectiveCoords1(this Coords1 these_coords) {

        if (these_coords.Coord_Space == CoordSpace.CameraSpace)
            return these_coords.F_Camera_Space;

        else if (these_coords.Coord_Space == CoordSpace.GlobalSpace)
            return these_coords.F_Global_Space;

        Debug_Functions.ForceExceptionForCoords(these_coords.Coord_Space);
        throw new Exception(); // Make compiler happy
    }

    // For type conversions
    internal static Vector2 ToVector2(this float f) => new(f, f);

    internal static Coords2 ProjectAlphaToCoords2(
        this float alpha,
        Vector2Line_Struct.Vector2Line v2l) =>
        Vector2_Extensions.Lerp(alpha, v2l.A.V2, v2l.B.V2).ToCoords2(v2l.Coord_Space);

}
