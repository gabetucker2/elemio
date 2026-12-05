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
                _X ??= new(V2.X, CoordDimension.X, Coord_Space);
                if (_X.Value.F != V2.X)
                    throw new Exception("X coordinate incongruent with V2.X");
                return _X.Value;
            }
        }

        private Coords1? _Y;
        internal Coords1 Y {
            get {
                _Y ??= new(V2.Y, CoordDimension.Y, Coord_Space);
                if (_Y.Value.F != V2.Y)
                    throw new Exception("Y coordinate incongruent with V2.Y");
                return _Y.Value;
            }
        }

        internal readonly Vector2 Camera_Space {
            get {
                return Coord_Space switch {
                    CoordSpace.CameraSpace => V2,
                    CoordSpace.GlobalSpace => new(
                        GlobalToCamera(V2.X, CoordDimension.X),
                        GlobalToCamera(V2.Y, CoordDimension.Y)
                    ),
                    _ => throw new ArgumentOutOfRangeException(nameof(Coord_Space))
                };
            }
        }

        internal readonly Vector2 Global_Space {
            get {
                return Coord_Space switch {
                    CoordSpace.CameraSpace => new(
                        CameraToGlobal(V2.X, CoordDimension.X),
                        CameraToGlobal(V2.Y, CoordDimension.Y)
                    ),
                    CoordSpace.GlobalSpace => V2,
                    _ => throw new ArgumentOutOfRangeException(nameof(Coord_Space))
                };
            }
        }

        private void ConstructRespectiveCoords(CoordSpace coord_space) {
            Coord_Space = coord_space;
        }

        public Coords2(Coords2 __Coords_Of_That_Type) {
            V2 = __Coords_Of_That_Type.V2;
            ConstructRespectiveCoords(__Coords_Of_That_Type.Coord_Space);
        }

        public Coords2(
            Vector2 __Coords_Of_That_Type,
            CoordSpace __Coord_Space) {

            V2 = __Coords_Of_That_Type;
            ConstructRespectiveCoords(__Coord_Space);
        }

        public Coords2(
            Coords1 __A,
            Coords1 __B) {

            ExceptionForIncongruentCoordSpace(__A, __B);

            V2 = new Vector2(__A.F, __B.F);
            ConstructRespectiveCoords(__A.Coord_Space);
        }

        public Coords2(
            float __A,
            float __B,
            CoordSpace __Coord_Space) {

            V2 = new Vector2(__A, __B);
            ConstructRespectiveCoords(__Coord_Space);
        }

        internal bool Equals(Coords2 c_other) {

            ExceptionForIncongruentCoordSpace(this, c_other);

            return Equals(c_other.V2);

        }

        internal bool Equals(Vector2 v2_other) =>
            (X.F == v2_other.X) && (Y.F == v2_other.Y);

        internal Coords2 Plus(Coords2 c_other) {

            ExceptionForIncongruentCoordSpace(this, c_other);
            return Plus(c_other.V2);
        }

        internal Coords2 Plus(Vector2 v2_other) =>
            new(X.F + v2_other.X, Y.F + v2_other.Y, Coord_Space);

        internal Coords2 Times(float mult) =>
            new(X.F * mult, Y.F * mult, Coord_Space);
    }

    internal static Coords2 NewWithCoordSpace(this Coords2 these_coords, CoordSpace new_coord_space) {
        if (these_coords.Coord_Space != new_coord_space) {
            CoordSpace converted_coord_space;
            Vector2 coords_new;

            switch (these_coords.Coord_Space) {
                case CoordSpace.CameraSpace:
                    converted_coord_space = CoordSpace.GlobalSpace;
                    coords_new = these_coords.Global_Space;
                    break;
                case CoordSpace.GlobalSpace:
                    converted_coord_space = CoordSpace.CameraSpace;
                    coords_new = these_coords.Camera_Space;
                    break;
                default:
                    throw new Exception();
            }

            return new(
                coords_new,
                converted_coord_space
            );
        }

        return these_coords;
    }

    internal static Coords1 ToCoords1(this Coords2 c2, CoordDimension coord_dimension_to_output) {
        if (coord_dimension_to_output == CoordDimension.X)
            return new Coords1(c2.X, CoordDimension.X, c2.Coord_Space);

        if (coord_dimension_to_output == CoordDimension.Y)
            return new Coords1(c2.Y, CoordDimension.Y, c2.Coord_Space);

        throw new Exception("CoordDimension type is invalid.");
    }

    internal static Vector2 ToVector2(this Coords2 these_coords) {
        if (these_coords.Coord_Space == CoordSpace.CameraSpace)
            return these_coords.Camera_Space;

        if (these_coords.Coord_Space == CoordSpace.GlobalSpace)
            return these_coords.Global_Space;

        throw new Exception();
    }

}
