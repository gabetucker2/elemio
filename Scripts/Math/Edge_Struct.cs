using System;

using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Edge_Struct {

    internal readonly struct Edge {

        internal readonly Coords2 Intercept; // Can't have X and Y intercept separate in case of horiz or vert lines
        internal readonly Direction2 Direction;

        // AGNOSTIC ROTATION
        public Edge(
            float coords_1D,
            CoordDimension coord_dimension,
            CoordSpace coord_space) {

            // Infer line based on global X/Y
            switch (coord_dimension) {
                case CoordDimension.X:
                    Intercept = new(coords_1D, 0f, coord_space);
                    Direction = new(coords_1D, 1f);
                    break;

                case CoordDimension.Y:
                    Intercept = new(0f, coords_1D, coord_space);
                    Direction = new(1f, coords_1D);
                    break;

                default:
                    throw new Exception();
            }
        }
        public Edge(Coords1 coords_1D)
            : this(coords_1D.F, coords_1D.Coord_Dimension, coords_1D.Coord_Space) { }

        // GNOSTIC ROTATION
        public Edge(Coords2 coords, Direction2 __Direction) {

            Intercept = coords;
            Direction = __Direction;
        }
        public Edge(
            Coords2 origin,
            Vector2 local_offset,
            Direction2 local_direction,
            Direction2 object_direction) {

            Intercept = origin.Plus(
                local_offset.RotateByD2(Vector2.Zero, object_direction)
            );
            Direction = local_direction.RotateByD2(object_direction);
        }
        public Edge(Vector2Line v2l) : this(v2l.A, v2l.Direction) { }

    }
}
