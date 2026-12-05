using Microsoft.Xna.Framework;
using System;

using static elemio.Coord_Structs;
using static elemio.Vector2Line_Struct;
using static elemio.Direction_Struct;
using static elemio.Debug_Functions;

namespace elemio;

internal static class Vector2_Extensions {

    // Linear interpolation between two points
    // Scaling factor 0 => p1, 1 => p2, 2 => p2 + delta, etc
    internal static Vector2 Lerp(
        float alpha,
        Vector2 a,
        Vector2 b) => new(
        Float_Extensions.Lerp(alpha, a.X, b.X),
        Float_Extensions.Lerp(alpha, a.Y, b.Y));

    internal static Coords2 Lerp(
        float alpha,
        Coords2 a,
        Coords2 b) {

        ExceptionForIncongruentCoordSpace(a, b);
        return new(Lerp(alpha, a.V2, b.V2), a.Coord_Space);
    }

    internal static Coords2 Lerp(
        float alpha,
        Vector2Line v2l) => Lerp(alpha, v2l.A, v2l.A);

    // Extrude, IMPORTANTLY, is a normalized version of lerping such that length of <-from,towards-> is 1
    internal static Vector2 Extrude(this Vector2 from, float units, Vector2 towards) {
        Vector2 delta = towards - from;
        float norm_factor = 1f / delta.Length();
        return new(
            from.X + delta.X*norm_factor*units,
            from.Y + delta.Y*norm_factor*units
        );
    }

    internal static Vector2 Extrude(this Vector2 from, float units, Direction2 direction) {
        return new(
            from.X + direction.Delta.X * units,
            from.Y + direction.Delta.Y * units
        );
    }

    internal static Coords2 Extrude(this Vector2Line line, float units) {
        float norm_factor = line.Length_Inverse;
        return new(
            line.A.X.F + line.Delta_V2.X * norm_factor * units,
            line.A.Y.F + line.Delta_V2.Y * norm_factor * units,
            line.Coord_Space
        );
    }

    internal static Coords2 ToCoords2(this Vector2 v2, CoordSpace coord_space)
        => new(v2, coord_space);

}
