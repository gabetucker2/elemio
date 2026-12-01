using Microsoft.Xna.Framework;
using System;
using static elemio.Line_Vectors;

namespace elemio;

public static class Vector2_Functions {

    public static Vector2 LERP_Vector2(float scalar, Vector2 p1, Vector2 p2) {
        return new Vector2(
            Float_Functions.LERP(scalar, p1.X, p2.X),
            Float_Functions.LERP(scalar, p1.Y, p2.Y)
        );
    }

    // scalar = 0 => on line_Vector.p1
    // scalar = 1 => on line_Vector.p2
    // scalar = 2 => extruded twice the distance from line_Vector.p2 is from line_Vector.p1
    // scalar = -1 => same for opposite direction
    public static Vector2 Extrude(this Vector2 p1, float scalar, Vector2 p2) {

        return new Vector2(
            Float_Functions.LERP(scalar, p1.X, p2.X),
            Float_Functions.LERP(scalar, p1.Y, p2.Y)
        );
    }

}
