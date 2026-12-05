using Microsoft.Xna.Framework;
using System;

using static elemio.Vector2_Extensions;
using static elemio.Coord_Structs;
using static elemio.Direction_Struct;

namespace elemio;

internal static class Vector2Line_Struct {
    internal struct Vector2Line {

        // Base variables
        internal readonly Coords2 A;
        internal readonly Coords2 B;

        // Constructors
        public Vector2Line( // Dangerous constructor: ensure agnostic Vector2Lines are deconstructed quickly
            Vector2 __A,
            Vector2 __B,
            CoordSpace __Coord_Space) : this() {

            A = new(__A, __Coord_Space);
            B = new(__B, __Coord_Space);
        }
        public Vector2Line(Coords2 __A, Coords2 __B) : this() {
            A = __A;
            B = __B;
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
                _Midpoint ??= Lerp(0.5f, A, B);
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
                _Delta_Unit_V2 ??= Delta_V2 * Length_Inverse;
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

        private float? _Length;
        internal float Length {
            get {
                _Length ??= Math_Helper.Hypotenuse(Delta_V2.X, Delta_V2.Y);
                return _Length.Value;
            }
        }

        private float? _Length_Inverse;
        internal float Length_Inverse {
            get {
                _Length_Inverse ??= Length == 0f
                    ? 0f
                    : 1f / Length;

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
                _Normalized_Slope ??= Float_Extensions.GetNormalizedSlope(A.V2, B.V2);
                return _Normalized_Slope.Value;
            }
        }

        private float? _Normalized_Inverse_Slope;
        internal float Normalized_Inverse_Slope {
            get {
                _Normalized_Inverse_Slope ??= Float_Extensions.GetInverseNormalizedSlope(A.V2, B.V2);
                return _Normalized_Inverse_Slope.Value;
            }
        }

        // Unit interval variables
        private Coords2? _B_Unit; // B_Unit such that <-A,B-> has B_Unit 1 unit from A on the line
        internal Coords2 B_Unit {
            get {
                _B_Unit ??= this.Extrude(1f);
                return _B_Unit.Value;
            }
        }

        private Coords2? _Midpoint_Unit;
        internal Coords2 Midpoint_Unit {
            get {
                _Midpoint_Unit ??= this.Extrude(0.5f);
                return _Midpoint_Unit.Value;
            }
        }
        internal Coords2 Center_Unit => Midpoint_Unit;

    }

    internal static Vector2Line Perpendicular(this Vector2Line v2l, float? alpha = null) {

        // Translate alpha from 1D to a 2D coordinate
        float alpha_1d = alpha ?? Server_Settings.alpha_perp_line_default;
        Coords2 alpha_coords = alpha_1d.ProjectAlphaToCoords2(v2l);

        // Create C3 such that <-A,C3-> ⊥ <-A,B-> and <-A,C3-> ∩ alpha_coords
        Coords2 c3 = new(
            alpha_coords.V2 + v2l.Delta_Inverse_V2,
            v2l.Coord_Space
        );

        // return <-A,C3->
        return new(v2l.A, c3);

    }

}
