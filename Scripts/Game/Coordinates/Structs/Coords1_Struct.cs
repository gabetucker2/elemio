using Microsoft.Xna.Framework;
using System;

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

        private void ConstructRespectiveCoords(
            CoordDimension coord_dimension,
            CoordSpace coord_space) {

            Coord_Space = coord_space;
            Coord_Dimension = coord_dimension;
        }

        public Coords1(
            float __Coords_Of_That_Type,
            CoordDimension __Coord_Dimension,
            CoordSpace __Coord_Space) {

            F = __Coords_Of_That_Type;
            ConstructRespectiveCoords(__Coord_Dimension, __Coord_Space);
        }

        public Coords1(
            Coords1 __Coords_Of_That_Type,
            CoordDimension __Coord_Dimension,
            CoordSpace __Coord_Space) {

            F = __Coords_Of_That_Type.F;
            ConstructRespectiveCoords(__Coord_Dimension, __Coord_Space);
        }
    }

    internal static Coords2 ProjectAlphaToCoords2(
        this Coords1 alpha,
        Vector2Line_Struct.Vector2Line v2l) {

        if (alpha.Coord_Space != v2l.Coord_Space)
            throw new Exception("Incongruent Coord_Spaces of arguments passed into function.");

        return alpha.F.ProjectAlphaToCoords2(v2l);
    }

}
