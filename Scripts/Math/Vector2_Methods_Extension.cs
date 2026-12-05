using Microsoft.Xna.Framework;
using System;

using static elemio.Coord_Structs;
using static elemio.Vector2Line_Struct;
using static elemio.Direction_Struct;
using static elemio.Debug_Functions;

namespace elemio;

internal static class Vector2_Methods_Extension {

    // Linear interpolation between two points
    // Scaling factor 0 => p1, 1 => p2, 2 => p2 + delta, etc
    internal static Vector2 Lerp(
        this Vector2 a,
        float alpha,
        Vector2 b) => new(
        Float_Functions_Extension.Lerp(alpha, a.X, b.X),
        Float_Functions_Extension.Lerp(alpha, a.Y, b.Y));

    // Extrude, IMPORTANTLY, is a normalized version of lerping
    //   such that length of <-from,towards-> is <-from,new-> with length 1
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

    internal static Coords2 ToCoords2(this Vector2 v2, CoordSpace coord_space)
        => new(v2, coord_space);

}
