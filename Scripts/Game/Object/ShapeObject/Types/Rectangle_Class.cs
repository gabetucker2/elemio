using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;
using static elemio.Edge_Struct;
using static elemio.Corner_Struct;

namespace elemio;

internal sealed class Rectangle : ShapeObject {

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

    private Edge? _Left_Edge;
    internal Edge Left_Edge {
        get {
            _Left_Edge ??= new(
                Center,
                new Vector2(0f, Width_Half),
                new Direction2(1f, 0f),
                Direction
            );
            return _Left_Edge.Value;
        }
    }

    private Edge? _Right_Edge;
    internal Edge Right_Edge {
        get {
            _Right_Edge ??= new(
                Center,
                new Vector2(0f, -Width_Half),
                new Direction2(1f, 0f),
                Direction
            );
            return _Right_Edge.Value;
        }
    }

    private Edge? _Top_Edge;
    internal Edge Top_Edge {
        get {
            _Top_Edge ??= new(
                Center,
                new Vector2(Height_Half, 0f),
                new Direction2(0f, 1f),
                Direction
            );
            return _Top_Edge.Value;
        }
    }

    private Edge? _Bottom_Edge;
    internal Edge Bottom_Edge {
        get {
            _Bottom_Edge ??= new(
                Center,
                new Vector2(-Height_Half, 0f),
                new Direction2(0f, 1f),
                Direction
            );
            return _Bottom_Edge.Value;
        }
    }

    private Corner? _Top_Left_Corner;
    internal Corner Top_Left_Corner {
        get {
            _Top_Left_Corner ??= new(
                Center,
                new Vector2(Height_Half, Width_Half),
                Direction
            );
            return _Top_Left_Corner.Value;
        }
    }

    private Corner? _Top_Right_Corner;
    internal Corner Top_Right_Corner {
        get {
            _Top_Right_Corner ??= new(
                Center,
                new Vector2(Height_Half, -Width_Half),
                Direction
            );
            return _Top_Right_Corner.Value;
        }
    }

    private Corner? _Bottom_Left_Corner;
    internal Corner Bottom_Left_Corner {
        get {
            _Bottom_Left_Corner ??= new(
                Center,
                new Vector2(-Height_Half, Width_Half),
                Direction
            );
            return _Bottom_Left_Corner.Value;
        }
    }

    private Corner? _Bottom_Right_Corner;
    internal Corner Bottom_Right_Corner {
        get {
            _Bottom_Right_Corner ??= new(
                Center,
                new Vector2(-Height_Half, -Width_Half),
                Direction
            );
            return _Bottom_Right_Corner.Value;
        }
    }

    private Coords2? _Left_Edge_Midpoint;
    internal Coords2 Left_Edge_Midpoint {
        get {
            _Left_Edge_Midpoint ??= Left_Edge.Intercept;
            return _Left_Edge_Midpoint.Value;
        }
    }

    private Coords2? _Right_Edge_Midpoint;
    internal Coords2 Right_Edge_Midpoint {
        get {
            _Right_Edge_Midpoint ??= Right_Edge.Intercept;
            return _Right_Edge_Midpoint.Value;
        }
    }

    private Coords2? _Top_Edge_Midpoint;
    internal Coords2 Top_Edge_Midpoint {
        get {
            _Top_Edge_Midpoint ??= Top_Edge.Intercept;
            return _Top_Edge_Midpoint.Value;
        }
    }

    private Coords2? _Bottom_Edge_Midpoint;
    internal Coords2 Bottom_Edge_Midpoint {
        get {
            _Bottom_Edge_Midpoint ??= Bottom_Edge.Intercept;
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
        Vector2Line v2l,
        float __Width)
        : this(
            v2l.Center.V2.X,
            v2l.Center.V2.Y,
            __Width,
            v2l.Length,
            v2l.Direction,
            v2l.Coord_Space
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
        float x_center,
        float y_center,
        float __Width,
        float __Height,
        Direction2? __Direction,
        CoordSpace __Coord_Space)
        : base(
            x_center,
            y_center,
            __Coord_Space,
            __Direction
        ) {

        _Width = __Width;
        _Height = __Height;
    }
}
