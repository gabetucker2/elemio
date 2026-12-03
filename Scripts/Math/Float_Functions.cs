using Microsoft.Xna.Framework;
using System;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Float_Functions {

    // Make it so when calculating a scalar from two points, it has fallbacks
    //   for when the points share X/Y values which would normally cause issues
    internal static float Get_Normalized_Slope(Vector2 p1, Vector2 p2) {
        if ((p1.X == p2.X && p1.Y == p2.Y)
            || p1.X == p2.X) {
            return 0f;
        }
        else if (p1.Y == p2.Y) {
            return float.PositiveInfinity;
        }
        else {
            return (p2.Y - p1.Y) / (p2.X - p1.X);
        }
    }

    // Make it so when you inverse a slope calculated from two points,
    //   it converts 0 to infinity and vice versa safely before inversing
    //   the slope itself.
    internal static float Inverse_Normalized_Slope(this float normalized_Slope) {
        if (normalized_Slope == 0f) {
            return float.PositiveInfinity;
        }
        else if (normalized_Slope == float.PositiveInfinity) {
            return 0f;
        }
        else {
            return -1f / normalized_Slope; // Inverse
        }
    }

    // Do both from two points
    internal static float Get_Inverse_Normalized_Slope(Vector2 p1, Vector2 p2) {
        return Get_Normalized_Slope(p1, p2).Inverse_Normalized_Slope();
    }

    // 0 == p1, 1 == p2; outside is outside either of the two
    internal static float LERP(float scalar, float v1, float v2) {
        return v1 + ((v2 - v1) * scalar);
    }

    // For handling coords
    internal static float Get_Respective_Coords1(this Coords1 these_coords) {

        if (these_coords.Coord_Space == Coord_Space_Enums.Camera_Space)
            return these_coords.F_Camera_Space;

        else if (these_coords.Coord_Space == Coord_Space_Enums.Global_Space)
            return these_coords.F_Global_Space;

        Debug_Functions.Force_Exception_For_Coords(these_coords.Coord_Space);
        throw new Exception(); // Make compiler happy
    }

    // For type conversions
    internal static Vector2 To_Vector2(this float f) {

        return new(f, f);
    }
}
