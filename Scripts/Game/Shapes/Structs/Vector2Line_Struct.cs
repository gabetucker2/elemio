using Microsoft.Xna.Framework;
using System;

using static elemio.Vector2_Functions;
using static elemio.Coord_Structs;
using static elemio.Direction_Struct;

namespace elemio;

internal static class Vector2Line_Struct {
    internal struct Vector2Line {

        // Base variables
        internal readonly Coords2 A;
        internal readonly Coords2 B;

        // Constructors
        internal Vector2Line( // Dangerous constructor: ensure agnostic Vector2Lines are deconstructed quickly
            Vector2 _v2a,
            Vector2 _v2b,
            CoordSpace _Coord_Space = CoordSpace.AgnosticSpace) : this() {

            A = new(_v2a, _Coord_Space);
            B = new(_v2b, _Coord_Space);
        }
        internal Vector2Line(Coords2 _A, Coords2 _B) : this() {
            A = _A;
            B = _B;
        }

        internal readonly CoordSpace Coord_Space {
            get {
                if (A.Coord_Space != B.Coord_Space)
                    throw new Exception("Incongruent _A and _B Coord_Space types passed into Vector2Line.");
                return A.Coord_Space;
            }
        }

        // Non-unit interval variables

        private Coords2? _Midpoint;
        internal Coords2 Midpoint {
            get {
                _Midpoint ??= new(
                    new Vector2(B.X.F - Delta_V2.X / 2f, B.Y.F - Delta_V2.Y / 2f),
                    Coord_Space
                );
                return _Midpoint.Value;
            }
        }

        internal Coords2 Center => Midpoint;

        private Vector2? _Delta_V2;
        internal Vector2 Delta_V2 {
            get {
                _Delta_V2 ??= new(B.X.F - A.X.F, B.Y.F - A.Y.F);
                return _Delta_V2.Value;
            }
        }

        private Vector2? _Delta_Inverse_V2;
        internal Vector2 Delta_Inverse_V2 { // Perpendicular
            get {
                _Delta_Inverse_V2 ??= new(-Delta_V2.Y, Delta_V2.X);
                return _Delta_Inverse_V2.Value;
            }
        }

        private Vector2? _Delta_Unit_V2;
        internal Vector2 Delta_Unit_V2 {
            get {
                _Delta_Unit_V2 ??= Delta_V2 == Vector2.Zero
                    ? Vector2.Zero
                    : Vector2.Normalize(Delta_V2);
                return _Delta_Unit_V2.Value;
            }
        }

        private Vector2? _Delta_Inverse_Unit_V2;
        internal Vector2 Delta_Inverse_Unit_V2 {
            get {
                _Delta_Inverse_Unit_V2 ??= new(-Delta_Unit_V2.Y, Delta_Unit_V2.X);
                return _Delta_Inverse_Unit_V2.Value;
            }
        }

        private Vector2Line? _Delta_Unit_V2L;
        internal Vector2Line Delta_Unit_V2L {
            get {
                _Delta_Unit_V2L ??= new(
                    A,
                    A.Plus(Delta_Unit_V2.To_Coords2(Coord_Space).Times(Length_Inverse))
                );
                return _Delta_Unit_V2L.Value;
            }
        }

        private Vector2Line? _Delta_Inverse_Unit_V2L;
        internal Vector2Line Delta_Inverse_Unit_V2L {
            get {
                _Delta_Unit_V2L ??= new(
                    A,
                    A.Plus(Delta_Inverse_Unit_V2.To_Coords2(Coord_Space).Times(Length_Inverse))
                );
                return _Delta_Inverse_Unit_V2L.Value;
            }
        }

        private float? _Length;
        internal float Length {
            get {
                _Length ??= MathF.Sqrt(MathF.Pow(Delta_V2.X, 2f) + MathF.Pow(Delta_V2.Y, 2f));
                return _Length.Value;
            }
        }

        private float? _Length_Inverse;
        internal float Length_Inverse {
            get {
                _Length_Inverse ??= 1f/Length;
                return _Length_Inverse.Value;
            }
        }

        private float? _Length_Half;
        internal float Length_Half {
            get {
                _Length_Half ??= Length / 2f;
                return _Length_Half.Value;
            }
        }

        private float? _Normalized_Slope;
        internal float Normalized_Slope {
            get {
                _Normalized_Slope ??= Float_Functions.Get_Normalized_Slope(A.V2, B.V2);
                return _Normalized_Slope.Value;
            }
        }

        private float? _Normalized_Inverse_Slope;
        internal float Normalized_Inverse_Slope {
            get {
                _Normalized_Inverse_Slope ??= Float_Functions.Get_Inverse_Normalized_Slope(A.V2, B.V2);
                return _Normalized_Inverse_Slope.Value;
            }
        }

        // Unit interval variables
        private Coords2? _B_Unit;
        internal Coords2 B_Unit {
            get {
                _B_Unit ??= new(
                    A.V2 + Delta_Unit_V2,
                    Coord_Space
                );
                return _B_Unit.Value;
            }
        }

        private Coords2? _Midpoint_Unit;
        internal Coords2 Midpoint_Unit {
            get {
                _Midpoint_Unit ??= new(
                    LERP_Vector2(0.5f, A.V2, B_Unit.V2),
                    Coord_Space
                );
                return _Midpoint_Unit.Value;
            }
        }
        internal Coords2 Center_Unit => Midpoint_Unit;

    }

    internal static Vector2Line Perpendicular(this Vector2Line v2l, float? alpha = null) {

        // Translate alpha from 1D to a 2D coordinate
        float alpha_1D = alpha ?? Server_Settings.alpha_perp_line_default;
        Coords2 alpha_coords = alpha_1D.Project_Alpha_To_Coords2(v2l);

        // Create C3 such that <-A,C3-> ⊥ <-A,B-> and <-A,C3-> ∩ alpha_coords
        Coords2 C3 = new(
            alpha_coords.V2 + v2l.Delta_Inverse_V2,
            v2l.Coord_Space
        );

        // return <-A,C3->
        return new(v2l.A, C3);

    }

    internal static string To_String(this Vector2Line v2l, string procedural_note = "") {
        return Debug_Functions.Struct_To_String(v2l, procedural_note);
    }

    internal static Direction2 To_Direction2(this Vector2Line V2L) {
        return new Direction2(V2L, false);
    }

}
