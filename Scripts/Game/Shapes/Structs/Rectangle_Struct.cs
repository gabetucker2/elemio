using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Shape_Structs {
    internal struct Rectangle : IShape {

        // !!! Rotate points with respect to center - implement new functions, do here and for circle, then update Shapes_draw to depend more on these points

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

        private float? _Width;
        internal float Width {
            readonly get => _Width.Value;
            set {
                _Width = value;
                Invalidate_Coords();
            }
        }

        private float? _Height;
        internal float Height {
            readonly get => _Height.Value;
            set {
                _Height = value;
                Invalidate_Coords();
            }
        }

        private float? _Width_Half;
        internal float Width_Half {
            get {
                _Width_Half ??= Width / 2f;
                return _Width_Half.Value;
            }
            set {
                _Width_Half = value;
                Invalidate_Coords();
            }
        }

        private float? _Height_Half;
        internal float Height_Half {
            get {
                _Height_Half ??= Height / 2f;
                return _Height_Half.Value;
            }
            set {
                _Height_Half = value;
                Invalidate_Coords();
            }
        }

        private Coords1? _Left_Edge;
        internal Coords1 Left_Edge {
            get {
                _Left_Edge ??= new(
                    CoordDimension.X,
                    Shape.Center.X.F - Width / 2f,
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
                    Shape.Center.X.F + Width / 2f,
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
                    Shape.Center.Y.F + Height / 2f,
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
                    Shape.Center.Y.F - Height / 2f,
                    Coord_Space
                );
                return _Bottom_Edge.Value;
            }
        }

        private Coords2? _Top_Left_Corner;
        internal Coords2 Top_Left_Corner {
            get {
                _Top_Left_Corner ??= new(
                    new(-Width_Half, -Height_Half),
                    Coord_Space
                );
                return _Top_Left_Corner.Value;
            }
        }

        private Coords2? _Top_Right_Corner;
        internal Coords2 Top_Right_Corner {
            get {
                _Top_Right_Corner ??= new(
                    new(Width_Half, -Height_Half),
                    Coord_Space
                );
                return _Top_Right_Corner.Value;
            }
        }

        private Coords2? _Bottom_Left_Corner;
        internal Coords2 Bottom_Left_Corner {
            get {
                _Bottom_Left_Corner ??= new(
                    new(-Width_Half, Height_Half),
                    Coord_Space
                );
                return _Bottom_Left_Corner.Value;
            }
        }

        private Coords2? _Bottom_Right_Corner;
        internal Coords2 Bottom_Right_Corner {
            get {
                _Bottom_Right_Corner ??= new(
                    new(Width_Half, Height_Half),
                    Coord_Space
                );
                return _Bottom_Right_Corner.Value;
            }
        }

        private Coords2? _Left_Edge_Midpoint;
        internal Coords2 Left_Edge_Midpoint {
            get {
                _Left_Edge_Midpoint ??= new(
                    new(-Width_Half, 0f),
                    Coord_Space
                );
                return _Left_Edge_Midpoint.Value;
            }
        }

        private Coords2? _Right_Edge_Midpoint;
        internal Coords2 Right_Edge_Midpoint {
            get {
                _Right_Edge_Midpoint ??= new(
                    new(Width_Half, 0f),
                    Coord_Space
                );
                return _Right_Edge_Midpoint.Value;
            }
        }

        private Coords2? _Top_Edge_Midpoint;
        internal Coords2 Top_Edge_Midpoint {
            get {
                _Top_Edge_Midpoint ??= new(
                    new(0f, -Height_Half),
                    Coord_Space
                );
                return _Top_Edge_Midpoint.Value;
            }
        }

        private Coords2? _Bottom_Edge_Midpoint;
        internal Coords2 Bottom_Edge_Midpoint {
            get {
                _Bottom_Edge_Midpoint ??= new(
                    new(0f, Height_Half),
                    Coord_Space
                );
                return _Bottom_Edge_Midpoint.Value;
            }
        }

        private void Invalidate_Coords() {
            _Left_Edge = null;
            _Right_Edge = null;
            _Top_Edge = null;
            _Bottom_Edge = null;

            _Top_Left_Corner = null;
            _Top_Right_Corner = null;
            _Bottom_Left_Corner = null;
            _Bottom_Right_Corner = null;

            _Left_Edge_Midpoint = null;
            _Right_Edge_Midpoint = null;
            _Top_Edge_Midpoint = null;
            _Bottom_Edge_Midpoint = null;
        }

        void IShape.Invalidate_Coords() {
            Invalidate_Coords();
        }

        internal Rectangle(
            Vector2Line _V2L,
            float _Width) {

            Coord_Space = _V2L.Coord_Space;
            Construct_Other(new Coords2(_V2L.Center.V2, Coord_Space), _Width, _V2L.Length, _V2L.To_Direction2());
        }

        internal Rectangle(
            Coords2 _Center,
            float _Width,
            float _Height,
            Direction2? __Direction = null) {

            Coord_Space = _Center.Coord_Space;
            Construct_Other(_Center, _Width, _Height, __Direction);
        }

        internal Rectangle(
            Vector2 _Center,
            float _Width,
            float _Height,
            CoordSpace _Coord_Space)
            : this(_Center, _Width, _Height, null, _Coord_Space) {
        }

        internal Rectangle(
            Vector2 _Center,
            float _Width,
            float _Height,
            Direction2? __Direction,
            CoordSpace _Coord_Space) {

            Coord_Space = _Coord_Space;
            Construct_Other(new Coords2(_Center, Coord_Space), _Width, _Height, __Direction);
        }

        private void Construct_Other(
            Coords2 _Center,
            float __Width,
            float __Height,
            Direction2? __Direction = null) {

            Center_Offset = Vector2.Zero; // Default; change later

            _Direction = __Direction.Value; // Must be initialized before Shape is accessed/constructed

            Shape.Center = _Center;

            _Width = __Width;
            _Height = __Height;

        }
    }
}
