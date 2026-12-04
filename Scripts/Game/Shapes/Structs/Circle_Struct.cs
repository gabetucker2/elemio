using System;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Shape_Structs {
    internal struct Circle : IShape {

        // !!! need to set up
        // !!! then need to better organize existing type conversion functions

        private Shape _Shape;
        internal Shape Shape {
            get {
                if (_Shape is null) {
                    _Shape = new Shape(Vector2.Zero, _Direction, Coord_Space);
                    _Shape.Add_Child(this);
                }
                return _Shape;
            }
        }

        private Direction2? _Direction; // Only for passing into new Shape

        internal Vector2 Center_Offset;
        private Coords2 Prev_Center;
        internal Coords2 Center {
            get {
                Coords2 new_center = Shape.Center.Plus(Center_Offset);
                if (!Prev_Center.Equals(new_center))
                    Prev_Center = new_center;
                Invalidate_Coords(); // Update coords only when the center changed from last access
                return new_center;
            }
        }

        private CoordSpace? _Coord_Space;
        internal CoordSpace Coord_Space {
            readonly get => _Coord_Space.Value;
            set {
                _Coord_Space = value;
                Invalidate_Coords();
            }
        }

        private float _Radius; // Never null
        internal float Radius {
            readonly get => _Radius;
            set {
                _Radius = value;
                _Diameter = value * 2f;
                Invalidate_Coords();
            }
        }

        private float? _Diameter;
        internal float Diameter {
            get {
                _Diameter ??= Radius*2f; // Fallback to Radius for reference
                return _Diameter.Value;
            }
            set {
                _Radius = value / 2f;
                _Diameter = value;
                Invalidate_Coords();
            }
        }

        private float? _Circumference;
        internal float Circumference {
            get {
                _Circumference ??= Radius * 2 * MathF.PI;
                return _Circumference.Value;
            }
        }

        private Coords1? _Left_Edge;
        internal Coords1 Left_Edge {
            get {
                _Left_Edge ??= new(
                    CoordDimension.X,
                    Shape.Center.X.F - Radius,
                    Coord_Space
                );
                return _Left_Edge.Value;
            }
        }

        private Coords1? _Right_Edge;
        internal Coords1 Right_Edge {
            get {
                _Right_Edge ??= new(
                    CoordDimension.X,
                    Shape.Center.X.F + Radius,
                    Coord_Space
                );
                return _Right_Edge.Value;
            }
        }

        private Coords1? _Top_Edge;
        internal Coords1 Top_Edge {
            get {
                _Top_Edge ??= new(
                    CoordDimension.Y,
                    Shape.Center.Y.F + Radius,
                    Coord_Space
                );
                return _Top_Edge.Value;
            }
        }

        private Coords1? _Bottom_Edge;
        internal Coords1 Bottom_Edge {
            get {
                _Bottom_Edge ??= new(
                    CoordDimension.Y,
                    Shape.Center.Y.F - Radius,
                    Coord_Space
                );
                return _Bottom_Edge.Value;
            }
        }

        private Coords2? _Left_Point;
        internal Coords2 Left_Point {
            get {
                _Left_Point ??= new(
                    Shape.Center.X.F - Radius,
                    0f,
                    Coord_Space
                );
                return _Left_Point.Value;
            }
        }

        private Coords2? _Right_Point;
        internal Coords2 Right_Point {
            get {
                _Right_Point ??= new(
                    Shape.Center.X.F + Radius,
                    0f,
                    Coord_Space
                );
                return _Right_Point.Value;
            }
        }

        private Coords2? _Top_Point;
        internal Coords2 Top_Point {
            get {
                _Top_Point ??= new(
                    0f,
                    Shape.Center.Y.F + Radius,
                    Coord_Space
                );
                return _Top_Point.Value;
            }
        }

        private Coords2? _Bottom_Point;
        internal Coords2 Bottom_Point {
            get {
                _Bottom_Point ??= new(
                    0f,
                    Shape.Center.Y.F - Radius,
                    Coord_Space
                );
                return _Bottom_Point.Value;
            }
        }

        private void Invalidate_Coords() {
            _Left_Edge = null;
            _Right_Edge = null;
            _Top_Edge = null;
            _Bottom_Edge = null;

            _Left_Point = null;
            _Right_Point = null;
            _Top_Point = null;
            _Bottom_Point = null;
        }

        void IShape.Invalidate_Coords() {
            Invalidate_Coords();
        }

        internal Circle(
            Coords2 _Center,
            float _Radius) {

            Coord_Space = _Center.Coord_Space;
            Shape.Center = _Center;
            Construct_Other(_Radius);

        }

        internal Circle(
            Vector2 _Center,
            float _Radius,
            CoordSpace _Coord_Space) {

            Coord_Space = _Coord_Space;
            Shape.Center = new(_Center, Coord_Space);
            Construct_Other(_Radius);

        }

        internal Circle(Vector2Line _V2L) {

            Coord_Space = _V2L.Coord_Space;
            Shape.Center = _V2L.Center;
            Construct_Other(_V2L.Length_Half);

        }

        private void Construct_Other(float _Radius) {

            Radius = _Radius;

        }
    }
}
