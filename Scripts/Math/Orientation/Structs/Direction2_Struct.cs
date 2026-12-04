using System;
using Microsoft.Xna.Framework;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Direction_Struct {
    internal struct Direction2 {

        private Vector2Line V2L;

        private Vector2? _V2_Unit_Circle;
        internal Vector2 V2_Unit_Circle {
            get {
                _V2_Unit_Circle ??= V2L.Delta_Unit_V2;
                return _V2_Unit_Circle.Value;
            }
        }

        private Vector2Line? _V2L_Unit_Circle;
        internal Vector2Line V2L_Unit_Circle {
            get {
                if (_V2L_Unit_Circle is null) {

                    // Translate so it's with respect to (0,0), rather than (A.X,A.Y)
                    Coords2 origin_unit_circle = new(0f, 0f);
                    Vector2 point_origin_delta = V2L.Delta_Unit_V2;
                    Vector2 point_unit_circle = origin_unit_circle + point_origin_delta;

                    _V2_Unit_Circle = point_unit_circle - origin_unit_circle;

                    _V2L_Unit_Circle = new(
                        origin_unit_circle,
                        point_unit_circle,
                        CoordSpace.AgnosticSpace
                    );
                }
                return _V2L_Unit_Circle.Value;
            }
        }

        private float? _Rads;
        internal float Rads {
            get {
                // (x,y) on unit circle = (cos(theta), sin(theta))
                _Rads ??= V2L.Delta_Unit_V2
            }
        }
        internal readonly float Theta => Rads;

        private float? _Degrees;
        internal float Degrees {
            get {
                _Degrees ??= V2L
            }
        }

        internal Direction2(Vector2Line? _V2L = null, bool ___external = true) : this() {

            if (___external)
                throw new Exception("Attempted to construct Direction2 without using proper function channels.");

            V2L = _V2L ?? Server_Settings.Default_Direction_V2L;

        }

    }

    // Functions
    internal static Direction2 Plus(this Direction2 A, Direction2 B) {
        return new(
            A.Rads + B.Rads
        );
    }

    // Constructors

    //   Agnostic
    internal static Direction2 New_Default_Direction() {
        return new Direction2(null, false);
    }

    //   Direction
    internal static Direction2 V2L_To_D2(this Vector2Line V2L) {

        return new Direction2(V2L, false);

    }

    internal static Direction2 Rotate_By_D2(this Direction2 D2, Direction2 D2_Offset) {

        Direction2 New_D2 = D2
    }

    //   Radians
    internal static Direction2 Rad_To_D2(this float theta) {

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

    internal static Direction2 Rotate_To_Rad(this Direction2 D2, float Theta) {

        return;
    }

    internal static Direction2 Rotate_By_Rad(this Direction2 D2, float Theta_Offset) {

        return D2.Rotate_To_Rad(D2.Theta + Theta_Offset);
    }

    //   Degrees

    internal static Direction2 Degree_To_D2(this float degree) {

        float theta = degree * Math_Helper.PI_Over_180;

        return theta.Rad_To_D2();
    }

    internal static Direction2 Rotate_By_Degrees(this Direction2 d2, float degree_offset) {

        float degree = d2.Degrees + degree_offset;
        return degree.Degree_To_D2();
    }

}
