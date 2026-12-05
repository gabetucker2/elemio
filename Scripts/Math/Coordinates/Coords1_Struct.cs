using System;

using static elemio.CoordSpace_Handler;

namespace elemio;

internal static partial class Coord_Structs {
    internal struct Coords1 {

        internal CoordSpace Coord_Space { get; private set; }
        internal CoordDimension Coord_Dimension { get; private set; }

        internal float F;
        internal readonly float F_Camera_Space {
            get {
                return Coord_Space switch {
                    CoordSpace.CameraSpace => F,
                    CoordSpace.GlobalSpace => GlobalToCamera(F, Coord_Dimension),
                    _ => throw new ArgumentOutOfRangeException("Accessed before construction")
                };
            }
        }

        internal readonly float F_Global_Space {
            get {
                return Coord_Space switch {
                    CoordSpace.CameraSpace => CameraToGlobal(F, Coord_Dimension),
                    CoordSpace.GlobalSpace => F,
                    _ => throw new ArgumentOutOfRangeException("Accessed before construction")
                };
            }
        }

        public Coords1(
            Coords1 __coords_of_that_type,
            CoordDimension __Coord_Dimension)
            : this(
                __coords_of_that_type.F,
                __Coord_Dimension,
                __coords_of_that_type.Coord_Space
            ) { }

        public Coords1(
            float __coords_of_that_type,
            CoordDimension __Coord_Dimension,
            CoordSpace __Coord_Space) {

            F = __coords_of_that_type;
            Coord_Dimension = __Coord_Dimension;
            Coord_Space = __Coord_Space;
        }
    }

}
