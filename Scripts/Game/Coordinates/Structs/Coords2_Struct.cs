using Microsoft.Xna.Framework;
using System;

namespace elemio;

internal static partial class Coord_Structs {
    internal struct Coords2 {
        internal CoordSpace Coord_Space { get; private set; }
        internal Vector2 V2 { get; private set; }

        private Coords1? _X;
        internal Coords1 X {
            get {
                _X ??= new(Coord_Space, CoordDimension.X, V2.X);
                if (_X.Value.F != V2.X)
                    throw new Exception("X coordinate incongruent with V2.X");
                return _X.Value;
            }
        }

        private Coords1? _Y;
        internal Coords1 Y {
            get {
                _Y ??= new(Coord_Space, CoordDimension.Y, V2.Y);
                if (_Y.Value.F != V2.Y)
                    throw new Exception("Y coordinate incongruent with V2.Y");
                return _Y.Value;
            }
        }

        internal readonly Vector2 Camera_Space {
            get {
                Debug_Functions.Exception_For_Agnostic_Coords(Coord_Space);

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
                Debug_Functions.Exception_For_Agnostic_Coords(Coord_Space);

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
            CoordSpace _Coord_Space,
            Vector2 _coords_of_that_type) {

            V2 = _coords_of_that_type;
            Construct_Respective_Coords(_Coord_Space);
        }

        internal Coords2(
            CoordSpace _Coord_Space,
            Coords1 _coords_of_that_type_1,
            Coords1 _coords_of_that_type_2) {

            V2 = new Vector2(_coords_of_that_type_1.F, _coords_of_that_type_2.F);
            Construct_Respective_Coords(_Coord_Space);
        }

        internal Coords2(
            CoordSpace _Coord_Space,
            float _coords_of_that_type_1,
            float _coords_of_that_type_2) {

            V2 = new Vector2(_coords_of_that_type_1, _coords_of_that_type_2);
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

            return new Coords2(Coord_Space, new Vector2(X.F + other_v2.X, Y.F + other_v2.Y));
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
                    Debug_Functions.Force_Exception_For_Coords(these_coords.Coord_Space);
                    throw new Exception();
            }

            return new(
                New_Coord_Space,
                coords_new
            );
        }

        return these_coords;
    }

    internal static Coords1 To_Coords1(this Coords2 c2, CoordDimension Coord_Dimension_To_Output) {
        if (Coord_Dimension_To_Output == CoordDimension.X)
            return new Coords1(c2.Coord_Space, CoordDimension.X, c2.X);

        if (Coord_Dimension_To_Output == CoordDimension.Y)
            return new Coords1(c2.Coord_Space, CoordDimension.Y, c2.Y);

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
}
