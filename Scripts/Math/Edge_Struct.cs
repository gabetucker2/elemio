using System;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Edge_Struct {

    internal readonly struct Edge {

        internal readonly Coords2 Intercept; // Can't have X and Y intercept separate in case of horiz or vert lines
        internal readonly Direction2 Direction;

        // AGNOSTIC ROTATION
        public Edge(float coords, CoordSpace coord_space, CoordDimension coord_dimension) {

            // Infer line based on global X/Y
            switch (coord_dimension) {
                case CoordDimension.X:
                    Intercept = new(coords, 0f, coord_space);
                    Direction = new(coords, 1f);
                    break;

                case CoordDimension.Y:
                    Intercept = new(0f, coords, coord_space);
                    Direction = new(1f, coords);
                    break;

                default:
                    throw new Exception();
            }
        }
        public Edge(Coords1 coords) : this(coords.F, coords.Coord_Space, coords.Coord_Dimension) { }

        // GNOSTIC ROTATION
        public Edge(Coords2 coords, Direction2 __Direction) {

            Intercept = coords;
            Direction = __Direction;
        }
        public Edge(Vector2Line v2l) : this(v2l.A, v2l.Direction) { }

    }
}
