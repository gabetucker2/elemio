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
                if (Coord_Space == CoordSpace.AgnosticSpace) {
                    throw new Exception("Tried to acces F_Camera_Space with agnostic Coords.");
                }

                return Coord_Space switch {
                    CoordSpace.CameraSpace => F,
                    CoordSpace.GlobalSpace => Global_To_Camera(F, Coord_Dimension),
                    _ => throw new ArgumentOutOfRangeException(nameof(Coord_Space))
                };
            }
        }

        internal readonly float F_Global_Space {
            get {
                if (Coord_Space == CoordSpace.AgnosticSpace) {
                    throw new Exception("Tried to acces F_Global_Space with agnostic Coords.");
                }

                return Coord_Space switch {
                    CoordSpace.CameraSpace => Camera_To_Global(F, Coord_Dimension),
                    CoordSpace.GlobalSpace => F,
                    _ => throw new ArgumentOutOfRangeException(nameof(Coord_Space))
                };
            }
        }

        private void Construct_Respective_Coords(
            CoordSpace _Coord_Space,
            CoordDimension _Coord_Dimension) {

            Coord_Space = _Coord_Space;
            Coord_Dimension = (CoordDimension)_Coord_Dimension;

            if (_Coord_Space != CoordSpace.CameraSpace
                && _Coord_Space != CoordSpace.GlobalSpace
                && _Coord_Space != CoordSpace.AgnosticSpace) {
                throw new Exception($"_Coord_Space value ({_Coord_Space}) not a valid type.");
            }
        }

        internal Coords1(
            CoordSpace _Coord_Space,
            CoordDimension _Coord_Dimension,
            float _coords_of_that_type) {

            F = _coords_of_that_type;
            Construct_Respective_Coords(_Coord_Space, _Coord_Dimension);
        }

        internal Coords1(
            CoordSpace _Coord_Space,
            CoordDimension _Coord_Dimension,
            Coords1 _coords_of_that_type) {

            F = _coords_of_that_type.F;
            Construct_Respective_Coords(_Coord_Space, _Coord_Dimension);
        }
    }

    internal static Coords2 Project_Alpha_To_Coords2(
        this Coords1 alpha,
        Vector2Line_Struct.Vector2Line v2l) {

        if (alpha.Coord_Space != v2l.Coord_Space)
            throw new Exception("Incongruent Coord_Spaces of arguments passed into function.");

        return alpha.F.Project_Alpha_To_Coords2(v2l);
    }
}
