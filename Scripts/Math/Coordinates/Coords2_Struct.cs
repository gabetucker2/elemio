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

        public Coords2(Coords2 coords_of_that_type)
            : this(
                coords_of_that_type.V2.X,
                coords_of_that_type.V2.Y,
                coords_of_that_type.Coord_Space
            ) { }

        public Coords2(
            Vector2 coords_of_that_type,
            CoordSpace __Coord_Space)
            : this(
                coords_of_that_type.X,
                coords_of_that_type.Y,
                __Coord_Space
            ) { }

        public Coords2(
            Coords1 a,
            Coords1 b)
            : this(
                a.F,
                b.F,
                a.Coord_Space
            ) {

            ExceptionForIncongruentCoordSpace(a, b);
        }

        public Coords2(
            float a,
            float b,
            CoordSpace __Coord_Space) {

            V2 = new Vector2(a, b);
            Coord_Space = __Coord_Space;
        }

    }

}
