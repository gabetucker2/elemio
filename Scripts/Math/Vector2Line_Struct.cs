using Microsoft.Xna.Framework;
using System;

using static elemio.Vector2_Functions;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Vector2Line_Struct {
    internal struct Vector2Line {

        internal Vector2Line(
            Vector2 _v1,
            Vector2 _v2,
            Coord_Space_Enums _Coord_Space = Coord_Space_Enums.Agnostic_Space) : this() {

            // Dangerous constructor: ensure agnostic Vector2Lines are deconstructed quickly
            C1 = new(_Coord_Space, _v1);
            C2 = new(_Coord_Space, _v2);
        }
        internal Vector2Line(Coords2 _C1, Coords2 _C2) : this() {
            C1 = _C1;
            C2 = _C2;
        }

        internal readonly Coord_Space_Enums Coord_Space {
            get {
                if (C1.Coord_Space != C2.Coord_Space)
                    throw new Exception("Incongruent _C1 and _C2 Coord_Space types passed into Vector2Line.");
                return C1.Coord_Space;
            }
        }

        // Non-unit interval variables

        internal readonly Coords2 C1;
        internal readonly Coords2 C2;

        private Coords2? _Midpoint;
        internal Coords2 Midpoint {
            get {
                _Midpoint ??= new(
                    Coord_Space,
                    new Vector2(C2.X.F - Delta.X / 2f, C2.Y.F - Delta.Y / 2f)
                );
                return _Midpoint.Value;
            }
        }

        internal Coords2 Center => Midpoint;

        private Vector2? _Delta;
        internal Vector2 Delta {
            get {
                _Delta ??= new(C2.X.F - C1.X.F, C2.Y.F - C1.Y.F);
                return _Delta.Value;
            }
        }

        private float? _Length;
        internal float Length {
            get {
                _Length ??= MathF.Sqrt(MathF.Pow(Delta.X, 2f) + MathF.Pow(Delta.Y, 2f));
                return _Length.Value;
            }
        }

        private float? _Normalized_Slope;
        internal float Normalized_Slope {
            get {
                _Normalized_Slope ??= Float_Functions.Get_Normalized_Slope(C1.V2, C2.V2);
                return _Normalized_Slope.Value;
            }
        }

        private float? _Normalized_Inverse_Slope;
        internal float Normalized_Inverse_Slope {
            get {
                _Normalized_Inverse_Slope ??= Float_Functions.Get_Inverse_Normalized_Slope(C1.V2, C2.V2);
                return _Normalized_Inverse_Slope.Value;
            }
        }

        private float? _Direction_Radians;
        internal float Direction_Radians {
            get {
                _Direction_Radians ??= MathF.Atan2(Direction_Unit_Vector.X, Direction_Unit_Vector.Y);
                return _Direction_Radians.Value;
            }
        }

        private float? _Direction_Degrees;
        internal float Direction_Degrees {
            get {
                _Direction_Degrees ??= MathHelper.ToDegrees(Direction_Radians);
                return _Direction_Degrees.Value;
            }
        }

        // Unit interval variables

        private Coords2? _C2_Unit;
        internal Coords2 C2_Unit {
            get {
                _C2_Unit ??= new(
                    Coord_Space,
                    C1.V2 + Delta_Unit_Vector
                );
                return _C2_Unit.Value;
            }
        }

        private Coords2? _Midpoint_Unit;
        internal Coords2 Midpoint_Unit {
            get {
                _Midpoint_Unit ??= new(
                    Coord_Space,
                    LERP_Vector2(0.5f, C1.V2, C2_Unit.V2)
                );
                return _Midpoint_Unit.Value;
            }
        }
        internal Coords2 Center_Unit => Midpoint_Unit;

        private Vector2? _Delta_Unit_Vector;
        internal Vector2 Delta_Unit_Vector {
            get {
                _Delta_Unit_Vector ??= Delta == Vector2.Zero
                    ? Vector2.Zero
                    : Vector2.Normalize(Delta);
                return _Delta_Unit_Vector.Value;
            }
        }

        internal Vector2 Direction_Unit_Vector => Delta_Unit_Vector;

        private float? _Length_Unit_Vector;
        internal float Length_Unit_Vector {
            get {
                _Length_Unit_Vector ??= (float?)1f;
                return (float)_Length_Unit_Vector;
            }
        }

    }

    internal static Vector2Line Perpendicular(this Vector2Line vl, float? _lateral_X = null) {

        float scalar = _lateral_X ?? 0.5f;
        Vector2 midpoint = LERP_Vector2(scalar, vl.C1.V2, vl.C2.V2);
        float slope = vl.Normalized_Inverse_Slope;
        Vector2 direction =
            float.IsInfinity(slope) ? Vector2.UnitY : Vector2.Normalize(new Vector2(1f, slope));
        Vector2 half_delta = direction * (vl.Length / 2f);

        return new Vector2Line(
            midpoint - half_delta,
            midpoint + half_delta,
            vl.Coord_Space
        );
    }

    internal static string To_String(this Vector2Line vl, string procedural_note = "") {
        return Debug_Functions.Struct_To_String(vl, procedural_note);
    }

}
