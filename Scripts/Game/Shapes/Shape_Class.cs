using System;
using System.Collections.Generic;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Shape_Structs;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Shape_Structs {
    internal class Shape {

        internal CoordSpace Coord_Space;

        internal Coords2 Center;
        
        private Direction2? _Direction;
        internal Direction2 Direction {
            get {
                _Direction ??= Server_Settings.Default_Direction_V2L.New_Direction2_From_V2L();
                return _Direction.Value;
            }
            set {
                _Direction = value;

                foreach (IShape child in _Children)
                    child.Invalidate_Coords();
            }
        }

        private void Construct_Other(
            Coords2 _Center,
            Direction2? _Direction = null) {

            Center = new(
                new Microsoft.Xna.Framework.Vector2(_Center.X.F, _Center.Y.F),
                Coord_Space
            );

            _Children = [];

            Direction = _Direction ?? New_Default_Direction();

        }

        internal Shape(
            Coords2 _Center,
            Direction2? _Direction = null) {

            Coord_Space = _Center.Coord_Space;

            Construct_Other(_Center, _Direction);
        }

        internal Shape(
            Microsoft.Xna.Framework.Vector2 _Center,
            CoordSpace _Coord_Space)
            : this(_Center, null, _Coord_Space) {
        }

        internal Shape(
            Microsoft.Xna.Framework.Vector2 _Center,
            Direction2? _Direction,
            CoordSpace _Coord_Space) {

            Coord_Space = _Coord_Space;

            Construct_Other(new Coords2(_Center, Coord_Space), _Direction);
        }

        internal Shape To_Space_As_New(CoordSpace New_Coord_Space) {
            return new(
                Center.To_Space_As_New(New_Coord_Space),
                Direction
            );
        }

        private List<IShape> _Children;
        private IReadOnlyList<IShape> Children {
            get {
                return _Children;
            }
        }

        internal void Add_Child<T>(T child) where T : struct, IShape {
            _Children.Add(child);
        }

    }
}
