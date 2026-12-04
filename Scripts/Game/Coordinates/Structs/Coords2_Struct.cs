using Microsoft.Xna.Framework;
using System;

using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;
using static elemio.Debug_Functions;

namespace elemio;

internal static partial class Coord_Structs {
    internal struct Coords2 {
        internal CoordSpace Coord_Space { get; private set; }
        internal Vector2 V2 { get; private set; }

        private Coords1? _X;
        internal Coords1 X {
            get {
                _X ??= new(CoordDimension.X, V2.X, Coord_Space);
                if (_X.Value.F != V2.X)
                    throw new Exception("X coordinate incongruent with V2.X");
                return _X.Value;
            }
        }

        private Coords1? _Y;
        internal Coords1 Y {
            get {
                _Y ??= new(CoordDimension.Y, V2.Y, Coord_Space);
                if (_Y.Value.F != V2.Y)
                    throw new Exception("Y coordinate incongruent with V2.Y");
                return _Y.Value;
            }
        }

        internal readonly Vector2 Camera_Space {
            get {
                Exception_For_Agnostic_Coords(Coord_Space);

                return Coord_Space switch {
                    CoordSpace.CameraSpace => V2,
                    CoordSpace.GlobalSpace => new(
                        Global_To_Camera(V2.X, CoordDimension.X),
                        Global_To_Camera(V2.Y, CoordDimension.Y)
                    ),
                    _ => throw new ArgumentOutOfRangeException(nameof(Coord_Space))
                };
            }
        }

        internal readonly Vector2 Global_Space {
            get {
                Exception_For_Agnostic_Coords(Coord_Space);

                return Coord_Space switch {
                    CoordSpace.CameraSpace => new(
                        Camera_To_Global(V2.X, CoordDimension.X),
                        Camera_To_Global(V2.Y, CoordDimension.Y)
                    ),
                    CoordSpace.GlobalSpace => V2,
                    _ => throw new ArgumentOutOfRangeException(nameof(Coord_Space))
                };
            }
        }

        private void Construct_Respective_Coords(CoordSpace _Coord_Space) {
            Coord_Space = _Coord_Space;
        }

        internal Coords2(Coords2 _coords_of_that_type) {
            V2 = _coords_of_that_type.V2;
            Construct_Respective_Coords(_coords_of_that_type.Coord_Space);
        }

        internal Coords2(
            Vector2 _coords_of_that_type,
            CoordSpace _Coord_Space) {

            V2 = _coords_of_that_type;
            Construct_Respective_Coords(_Coord_Space);
        }

        internal Coords2(
            Coords1 A,
            Coords1 B) {

            Exception_For_Incongruent_CoordSpace(A, B);

            V2 = new Vector2(A.F, B.F);
            Construct_Respective_Coords(A.Coord_Space);
        }

        internal Coords2(
            float A,
            float B,
            CoordSpace _Coord_Space) {

            V2 = new Vector2(A, B);
            Construct_Respective_Coords(_Coord_Space);
        }

        internal bool Equals(Coords2 other_coords2) {

            if (Coord_Space != other_coords2.Coord_Space)
                throw new Exception($"Coord_Space mismatch between {Coord_Space} and {other_coords2.Coord_Space}");

            return Equals(other_coords2.V2);

        }

        internal bool Equals(Vector2 other_v2) {

            return (X.F == other_v2.X) && (Y.F == other_v2.Y);
        }

        internal Coords2 Plus(Coords2 other_coords2) {

            if (Coord_Space != other_coords2.Coord_Space)
                throw new Exception($"Coord_Space mismatch between {Coord_Space} and {other_coords2.Coord_Space}");

            return Plus(other_coords2.V2);
        }

        internal Coords2 Plus(Vector2 other_v2) {

            return new(X.F + other_v2.X, Y.F + other_v2.Y, Coord_Space);
        }

        internal Coords2 Times(float mult) {
            return new(X.F * mult, Y.F * mult, Coord_Space);
        }
    }

    internal static Coords2 To_Space_As_New(this Coords2 these_coords, CoordSpace _New_Coord_Space) {
        if (these_coords.Coord_Space != _New_Coord_Space) {
            CoordSpace New_Coord_Space;
            Vector2 coords_new;

            switch (these_coords.Coord_Space) {
                case CoordSpace.CameraSpace:
                    New_Coord_Space = CoordSpace.GlobalSpace;
                    coords_new = these_coords.Global_Space;
                    break;
                case CoordSpace.GlobalSpace:
                    New_Coord_Space = CoordSpace.CameraSpace;
                    coords_new = these_coords.Camera_Space;
                    break;
                default:
                    Force_Exception_For_Coords(these_coords.Coord_Space);
                    throw new Exception();
            }

            return new(
                coords_new,
                New_Coord_Space
            );
        }

        return these_coords;
    }

    internal static Coords1 To_Coords1(this Coords2 c2, CoordDimension Coord_Dimension_To_Output) {
        if (Coord_Dimension_To_Output == CoordDimension.X)
            return new Coords1(CoordDimension.X, c2.X, c2.Coord_Space);

        if (Coord_Dimension_To_Output == CoordDimension.Y)
            return new Coords1(CoordDimension.Y, c2.Y, c2.Coord_Space);

        throw new Exception("CoordDimension type is invalid.");
    }

    internal static Vector2 To_Vector2(this Coords2 these_coords) {
        if (these_coords.Coord_Space == CoordSpace.CameraSpace)
            return these_coords.Camera_Space;

        if (these_coords.Coord_Space == CoordSpace.GlobalSpace)
            return these_coords.Global_Space;

        Debug_Functions.Force_Exception_For_Coords(these_coords.Coord_Space);
        throw new Exception();
    }

    internal static Coords2 Rotate_By_Direction_Respect_To_Anchor(this Coords2 C1, Coords2 anchor, Direction2 D) {

        Vector2Line anchor_to_C1 = new(anchor, C1);

        anchor_to_C1.Delta_Unit_V2

    }

    internal static Coords2 Rotate_To_Direction_Respect_To_Anchor(this Coords2 C1, Coords2 anchor, Direction2 D) {

        Vector2Line anchor_to_C1 = new(anchor, C1);

        anchor_to_C1.Delta_Unit_V2

    }

    internal static Coords2 Rotate_Rads_Respect_To_Anchor(this Coords2 C1, Coords2 anchor, float rads) {

        Vector2Line anchor_to_C1_line = new(anchor, C1);
        Direction2 anchor_to_C2_direction = anchor_to_C1_line.To_Direction2().Rotate_By_Rads(rads);

    }

}
