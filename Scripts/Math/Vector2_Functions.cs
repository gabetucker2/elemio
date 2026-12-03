using Microsoft.Xna.Framework;
using System;
using static elemio.Coord_Structs;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static class Vector2_Functions {

    // Linear interpolation between two points
    // Scaling factor 0 => p1, 1 => p2, 2 => p2 + p1_to_p2_delta, etc
    internal static Vector2 LERP_Vector2(
        float scalar,
        Vector2 v1,
        Vector2 v2) {

        return new Vector2(
            Float_Functions.LERP(scalar, v1.X, v2.X),
            Float_Functions.LERP(scalar, v1.Y, v2.Y)
        );
    }

    internal static Vector2 LERP_Vector2(
        float scalar,
        Coords2 c1,
        Coords2 c2) {

        return LERP_Vector2(scalar, c1.V2, c2.V2);
    }

    internal static Vector2 LERP_Vector2(
        float scalar,
        Vector2Line vl) {

        return LERP_Vector2(scalar, vl.C1, vl.C1);
    }

    // Linear interpolation from one point towards a direction
    // Direction is inferred using Vector2Line if that's the override used
    // Normalized means <-p_from,p_towards->.Length = 1;
    // Non-normalized means it preserves the default length.
    // Then the scalar operates on the calculated length.
    internal static Vector2 Extrude_Normalized(this Vector2 p_from, float scalar, Vector2 p_towards) {

        return p_from.Extrude_Normalized(scalar, new Vector2Line(p_from, p_towards));

    }

    internal static Vector2 Extrude(this Vector2 p_from, float scalar, Vector2Line L_direction) {

        return LERP_Vector2(scalar, p_from, p_from + L_direction.Delta);

    }

    internal static Vector2 Extrude_Normalized(this Vector2 p_from, float scalar, Vector2Line L_direction) {

        Vector2 p_towards = p_from + L_direction.Delta;
        Vector2 p_to_normalized = LERP_Vector2(1f / L_direction.Length, p_from, p_towards);
        Vector2 p_extruded_normalized = LERP_Vector2(scalar, p_from, p_to_normalized);

        return p_extruded_normalized;

    }

    // Coords
    internal static Coords2 To_Coords2(this Vector2 v2, Coord_Space_Enums Coord_Space) {

        if (Coord_Space == Coord_Space_Enums.Camera_Space)
            return new(Coord_Space, v2);

        else if (Coord_Space == Coord_Space_Enums.Global_Space)
            return new(Coord_Space, v2);

        Debug_Functions.Force_Exception_For_Coords(Coord_Space);
        throw new Exception(); // Make compiler happy
    }

}
