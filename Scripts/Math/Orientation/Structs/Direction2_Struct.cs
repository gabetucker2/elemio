using System;
using Microsoft.Xna.Framework;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Direction_Struct {
    internal struct Direction2 {

        internal Vector2Line V2L;
        internal readonly Coords2 Anchor => V2L.A;
        internal float Radians;
        internal readonly float Theta => Radians;
        internal float Degrees;

        internal Direction2(Vector2Line? _V2L = null, bool ___external = true) : this() {

            if (___external)
                throw new Exception("Attempted to construct Direction2 without using proper function channels.");

            V2L = _V2L ?? Server_Settings.Default_Direction_V2L;

        }

    }

    // Constructors
    internal static Direction2 New_Default_Direction() {
        return new Direction2(null, false);
    }
    internal static Direction2 New_Direction2_From_V2L(this Vector2Line V2L) {
        return new Direction2(V2L, false);
    }
    internal static Direction2 New_Direction2_From_Radian(this float theta) {

        // (x,y) on unit circle = (cos(theta), sin(theta))
        Vector2 point_on_unit_circle = new(
            MathF.Cos(theta),
            MathF.Sin(theta)
        );

        Vector2Line V2L = new(
            new Vector2(0f, 0f),
            point_on_unit_circle
        );

        return new Direction2(V2L, false);

    }

    private readonly static float pi_over_180 = MathF.PI / 180f;
    internal static Direction2 New_Direction2_From_Degree(this float degree) {

        float theta = degree*pi_over_180;

        return theta.New_Direction2_From_Radian();
    }

    // Helper functions
    internal static Direction2 Rotate_Degrees(this Direction2 d2, float degree_offset) {

        float degree = d2.Degrees + degree_offset;
        return degree.New_Direction2_From_Degree();
    }

    internal static Direction2 Rotate_Radians(this Direction2 d2, float theta_offset) {

        float theta = d2.Theta + theta_offset;
        return theta.New_Direction2_From_Radian();
    }

}
