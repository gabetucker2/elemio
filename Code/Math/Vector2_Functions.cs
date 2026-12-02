using Microsoft.Xna.Framework;
using static elemio.Line_Vectors;

namespace elemio;

public static class Vector2_Functions {

    // Linear interpolation between two points
    // Scaling factor 0 => p1, 1 => p2, 2 => p2 + p1_to_p2_delta, etc
    public static Vector2 LERP_Vector2(float scalar, Vector2 p1, Vector2 p2) {
        return LERP_Vector2(scalar, new VectorLine(p1, p2));
    }

    public static Vector2 LERP_Vector2(float scalar, VectorLine vl) {
        return new Vector2(
            Float_Functions.LERP(scalar, vl.p1.X, vl.p2.X),
            Float_Functions.LERP(scalar, vl.p1.Y, vl.p2.Y)
        );
    }

    // Linear interpolation from one point towards a direction
    // Direction is inferred using VectorLine if that's the override used
    // Normalized means <-p_from,p_towards->.Length = 1;
    // Non-normalized means it preserves the default length.
    // Then the scalar operates on the calculated length.
    public static Vector2 Extrude_Normalized(this Vector2 p_from, float scalar, Vector2 p_towards) {

        return p_from.Extrude_Normalized(scalar, new VectorLine(p_from, p_towards));

    }

    public static Vector2 Extrude(this Vector2 p_from, float scalar, VectorLine L_direction) {

        return LERP_Vector2(
            scalar,
            p_from,
            p_from + L_direction.Delta
        );

    }

    public static Vector2 Extrude_Normalized(this Vector2 p_from, float scalar, VectorLine L_direction) {

        Vector2 p_towards = p_from + L_direction.Delta;
        Vector2 p_to_normalized = LERP_Vector2(1f/L_direction.Length, p_from, p_towards);
        Vector2 p_extruded_normalized = LERP_Vector2(scalar, p_from, p_to_normalized);

        return p_extruded_normalized;

    }

}
