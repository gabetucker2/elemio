using Microsoft.Xna.Framework;
using System;

using static elemio.Vector2_Methods_Extension;
using static elemio.Coord_Structs;
using static elemio.Direction_Struct;

namespace elemio;

internal static partial class Vector2Line_Struct {
    internal struct Vector2Line {

        // Base variables
        internal readonly Coords2 A;
        internal readonly Coords2 B;

        // Constructors
        public Vector2Line(Coords2 __A, Coords2 __B)
            : this(
                __A.V2.X,
                __A.V2.Y,
                __B.V2.X,
                __B.V2.Y,
                __A.Coord_Space
            ) {

            if (__A.Coord_Space != __B.Coord_Space)
                throw new Exception("Incongruent A and B Coord_Space types passed into Vector2Line.");
        }

        public Vector2Line( // Dangerous constructor: ensure agnostic Vector2Lines are deconstructed quickly
            Vector2 __A,
            Vector2 __B,
            CoordSpace __Coord_Space)
            : this(
                __A.X,
                __A.Y,
                __B.X,
                __B.Y,
                __Coord_Space
            ) { }

        public Vector2Line(
            float a_x,
            float a_y,
            float b_x,
            float b_y,
            CoordSpace __Coord_Space) : this() {

            A = new(a_x, a_y, __Coord_Space);
            B = new(b_x, b_y, __Coord_Space);
        }

        internal readonly CoordSpace Coord_Space {
            get {
                if (A.Coord_Space != B.Coord_Space)
                    throw new Exception("Incongruent _A and _B Coord_Space types passed into Vector2Line.");
                return A.Coord_Space;
            }
        }

        private Direction2? _Direction;
        internal Direction2 Direction {
            get {
                _Direction ??= new(Delta.X, Delta.Y);
                return _Direction.Value;
            }
        }

        // Non-unit interval variables

        private Coords2? _Midpoint;
        internal Coords2 Midpoint {
            get {
                _Midpoint ??= A.Lerp(0.5f, B);
                return _Midpoint.Value;
            }
        }

        internal Coords2 Center => Midpoint;

        private Vector2? _Delta;
        internal Vector2 Delta {
            get {
                _Delta ??= new(B.X.F - A.X.F, B.Y.F - A.Y.F);
                return _Delta.Value;
            }
        }

        private Vector2? _Delta_Inverse;
        internal Vector2 Delta_Inverse { // Perpendicular
            get {
                _Delta_Inverse ??= new(-Delta.Y, Delta.X);
                return _Delta_Inverse.Value;
            }
        }

        private Vector2? _Delta_Unit;
        internal Vector2 Delta_Unit {
            get {
                _Delta_Unit ??= Delta * Length_Inverse;
                return _Delta_Unit.Value;
            }
        }

        private Vector2? _Delta_Inverse_Unit;
        internal Vector2 Delta_Inverse_Unit {
            get {
                _Delta_Inverse_Unit ??= new(-Delta_Unit.Y, Delta_Unit.X);
                return _Delta_Inverse_Unit.Value;
            }
        }

        private float? _Length;
        internal float Length {
            get {
                _Length ??= Math_Helper.Hypotenuse(Delta.X, Delta.Y);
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
                _Normalized_Slope ??= Float_Functions_Extension.GetNormalizedSlope(A.V2, B.V2);
                return _Normalized_Slope.Value;
            }
        }

        private float? _Normalized_Inverse_Slope;
        internal float Normalized_Inverse_Slope {
            get {
                _Normalized_Inverse_Slope ??= Float_Functions_Extension.GetInverseNormalizedSlope(A.V2, B.V2);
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

}
