using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Shape_Structs {
    internal struct Rectangle : IShape {

        // !!! Rotate points with respect to center - implement new functions, do here and for circle, then update Shapes_draw to depend more on these points

        private Shape _Shape;
        internal readonly Shape Shape => _Shape;

        internal Vector2 Center_Offset;
        private Coords2 Prev_Center;
        internal Coords2 Center {
            get {
                Coords2 new_center = Shape.Center.Plus(Center_Offset);
                if (!Prev_Center.Equals(new_center))
                    Prev_Center = new_center;
                    InvalidateCoords(); // Update coords only when the center changed from last access
                return new_center;
            }
        }

        private CoordSpace? _Coord_Space;
        internal CoordSpace Coord_Space {
            readonly get => _Coord_Space.Value;
            set {
                _Coord_Space = value;
                InvalidateCoords();
            }
        }

        private float? _Width;
        internal float Width {
            readonly get => _Width.Value;
            set {
                _Width = value;
                InvalidateCoords();
            }
        }

        private float? _Height;
        internal float Height {
            readonly get => _Height.Value;
            set {
                _Height = value;
                InvalidateCoords();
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
                InvalidateCoords();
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
                InvalidateCoords();
            }
        }

        private Coords1? _Left_Edge;
        internal Coords1 Left_Edge {
            get {
                _Left_Edge ??= new(
                    Shape.Center.X.F - Width / 2f,
                    CoordDimension.X,
                    Coord_Space
                );
                return _Left_Edge.Value;
            }
        }

        private Coords1? _Right_Edge;
        internal Coords1 Right_Edge {
            get {
                _Right_Edge ??= new(
                    Shape.Center.X.F + Width / 2f,
                    CoordDimension.X,
                    Coord_Space
                );
                return _Right_Edge.Value;
            }
        }

        private Coords1? _Top_Edge;
        internal Coords1 Top_Edge {
            get {
                _Top_Edge ??= new(
                    Shape.Center.Y.F + Height / 2f,
                    CoordDimension.Y,
                    Coord_Space
                );
                return _Top_Edge.Value;
            }
        }

        private Coords1? _Bottom_Edge;
        internal Coords1 Bottom_Edge {
            get {
                _Bottom_Edge ??= new(
                    Shape.Center.Y.F - Height / 2f,
                    CoordDimension.Y,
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

        private void InvalidateCoords() {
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

        void IShape.InvalidateCoords() {
            InvalidateCoords();
        }

        public Rectangle(
            Vector2Line __V2L,
            float __Width) {

            Coord_Space = __V2L.Coord_Space; 
            ConstructOther(new Coords2(__V2L.Center.V2, Coord_Space), __Width, __V2L.Length, new Direction2(__V2L));
        }

        public Rectangle(
            Coords2 __Center,
            float __Width,
            float __Height,
            Direction2? __Direction = null) {

            Coord_Space = __Center.Coord_Space;
            ConstructOther(__Center, __Width, __Height, __Direction);
        }

        public Rectangle(
            Vector2 __Center,
            float __Width,
            float __Height,
            Direction2? __Direction,
            CoordSpace __Coord_Space) {

            Coord_Space = __Coord_Space;
            ConstructOther(new Coords2(__Center, Coord_Space), __Width, __Height, __Direction);
        }

        private void ConstructOther(
            Coords2 __Center,
            float __Width,
            float __Height,
            Direction2? __Direction = null) {

            Center_Offset = Vector2.Zero; // Default; change later

            _Shape = new Shape(new(Vector2.Zero, __Center.Coord_Space), __Direction);
            _Shape.AddChild(this);

            Shape.Center = __Center;

            _Width = __Width;
            _Height = __Height;

        }
    }
}
