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

        private Coords2? _Center;
        internal Coords2 Center {
            get => _Center.Value;
            set {
                _Center = value;
                UpdateChildren();
            }
        }

        private Direction2? _Direction;
        internal Direction2 Direction {
            get => _Direction.Value;
            set {
                _Direction = value;
                UpdateChildren();
            }
        }

        private void UpdateChildren() {
            foreach (IShape child in _Children) // Child IShapes have to update positions now
                child.InvalidateCoords();
        }

        private void ConstructOther(
            float __X_Center,
            float __Y_Center,
            CoordSpace __Coord_Space,
            Direction2? __Direction) {

            Coord_Space = __Coord_Space;

            Center = new(__X_Center, __Y_Center, __Coord_Space);

            _Children = [];

            _Direction = __Direction ?? Server_Settings.Default_Direction;

        }

        internal Shape(
            Coords2 __Center,
            Direction2? __Direction = null) =>
            ConstructOther(__Center.V2.X, __Center.V2.Y, __Center.Coord_Space, __Direction);

        internal Shape(
            Microsoft.Xna.Framework.Vector2 __Center,
            CoordSpace __Coord_Space,
            Direction2? __Direction = null) =>
            ConstructOther(__Center.X, __Center.Y, __Coord_Space, __Direction);

        internal Shape(
            Coords1 __X_Center,
            Coords1 __Y_Center,
            CoordSpace __Coord_Space,
            Direction2? __Direction = null) =>
            ConstructOther(__X_Center.F, __X_Center.F, __Coord_Space, __Direction);

        internal Shape(
            float __X_Center,
            float __Y_Center,
            CoordSpace __Coord_Space,
            Direction2? __Direction = null) =>
            ConstructOther(__X_Center, __X_Center, __Coord_Space, __Direction);

        internal Shape ToCoordSpace(CoordSpace new_coord_space) => new(
            Center,
            Direction
        );

        private List<IShape> _Children;
        private IReadOnlyList<IShape> Children {
            get {
                return _Children;
            }
        }

        internal void AddChild<T>(T child) where T : struct, IShape {
            _Children.Add(child);
        }

    }
}
