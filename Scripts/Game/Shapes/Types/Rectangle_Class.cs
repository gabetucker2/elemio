using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal sealed class Rectangle : Shape {
    // !!! Rotate points with respect to center - implement new functions,
    // do here and for circle, then update Shape_Draw to depend more on these points

    private float _Width;
    internal float Width {
        get => _Width;
        set {
            _Width = value;
            InvalidateCoords();
        }
    }

    private float _Height;
    internal float Height {
        get => _Height;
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
    }

    private float? _Height_Half;
    internal float Height_Half {
        get {
            _Height_Half ??= Height / 2f;
            return _Height_Half.Value;
        }
    }

    private Coords1? _Left_Edge;
    internal Coords1 Left_Edge {
        get {
            _Left_Edge ??= new(
                Center.X.F - Width / 2f,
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
                Center.X.F + Width / 2f,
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
                Center.Y.F + Height / 2f,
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
                Center.Y.F - Height / 2f,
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

    protected override void InvalidateCoords() {
        _Width_Half = null;
        _Height_Half = null;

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

    public Rectangle(
        Vector2Line __v2l,
        float __Width)
        : this(
            __v2l.Center.V2.X,
            __v2l.Center.V2.Y,
            __Width,
            __v2l.Length,
            __v2l.Direction,
            __v2l.Coord_Space
        ) { }

    public Rectangle(
        Coords2 __Center,
        float __Width,
        float __Height,
        Direction2? __Direction = null)
        : this(
            __Center.V2.X,
            __Center.V2.Y,
            __Width,
            __Height,
            __Direction,
            __Center.Coord_Space
        ) { }

    public Rectangle(
        Vector2 __Center,
        float __Width,
        float __Height,
        Direction2? __Direction,
        CoordSpace __Coord_Space)
        : this(
            __Center.X,
            __Center.Y,
            __Width,
            __Height,
            __Direction,
            __Coord_Space
        ) { }

    public Rectangle(
        float __x_center,
        float __y_center,
        float __Width,
        float __Height,
        Direction2? __Direction,
        CoordSpace __Coord_Space)
        : base(
            __x_center,
            __y_center,
            __Coord_Space,
            __Direction
        ) {

        _Width = __Width;
        _Height = __Height;
    }
}
