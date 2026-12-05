using Microsoft.Xna.Framework;
using System;

using static elemio.Debug_Functions;
using static elemio.CoordSpace_Handler;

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

        public Coords2(Coords2 __coords_of_that_type)
            : this(
                __coords_of_that_type.V2.X,
                __coords_of_that_type.V2.Y,
                __coords_of_that_type.Coord_Space
            ) { }

        public Coords2(
            Vector2 __coords_of_that_type,
            CoordSpace __Coord_Space)
            : this(
                __coords_of_that_type.X,
                __coords_of_that_type.Y,
                __Coord_Space
            ) { }

        public Coords2(
            Coords1 __a,
            Coords1 __b)
            : this(
                __a.F,
                __b.F,
                __a.Coord_Space
            ) {

            ExceptionForIncongruentCoordSpace(__a, __b);
        }

        public Coords2(
            float __a,
            float __b,
            CoordSpace __Coord_Space) {

            V2 = new Vector2(__a, __b);
            Coord_Space = __Coord_Space;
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

}
