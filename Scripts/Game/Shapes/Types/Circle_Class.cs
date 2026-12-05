using System;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal sealed class Circle : Shape {
    private float _Radius;
    internal float Radius {
        get => _Radius;
        set {
            _Radius = value;
            InvalidateCoords();
        }
    }

    private float? _Diameter;
    internal float Diameter {
        get {
            _Diameter ??= Radius * 2f;
            return _Diameter.Value;
        }
        set {
            _Radius = value / 2f;
            InvalidateCoords();
            _Diameter = value;
        }
    }

    private float? _Circumference;
    internal float Circumference {
        get {
            _Circumference ??= Radius * 2f * MathF.PI;
            return _Circumference.Value;
        }
    }

    private Coords1? _Left_Edge;
    internal Coords1 Left_Edge {
        get {
            _Left_Edge ??= new(
                Center.X.F - Radius,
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
                Center.X.F + Radius,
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
                Center.Y.F + Radius,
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
                Center.Y.F - Radius,
                CoordDimension.Y,
                Coord_Space
            );
            return _Bottom_Edge.Value;
        }
    }

    private Coords2? _Left_Point;
    internal Coords2 Left_Point {
        get {
            _Left_Point ??= new(
                Center.X.F - Radius,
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
                Center.X.F + Radius,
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
                Center.Y.F + Radius,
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
                Center.Y.F - Radius,
                Coord_Space
            );
            return _Bottom_Point.Value;
        }
    }

    protected override void InvalidateCoords() {
        _Diameter = null;
        _Circumference = null;

        _Left_Edge = null;
        _Right_Edge = null;
        _Top_Edge = null;
        _Bottom_Edge = null;

        _Left_Point = null;
        _Right_Point = null;
        _Top_Point = null;
        _Bottom_Point = null;
    }

    public Circle(
        Coords2 __Center,
        float __Radius)
        : this(
            __Center.V2.X,
            __Center.V2.Y,
            __Radius,
            __Center.Coord_Space
        ) { }

    public Circle(
        Vector2 __Center,
        float __Radius,
        CoordSpace __Coord_Space)
        : this(
            __Center.X,
            __Center.Y,
            __Radius,
            __Coord_Space
        ) { }

    public Circle(Vector2Line __v2l)
        : this(
            __v2l.Center.V2.X,
            __v2l.Center.V2.Y,
            __v2l.Length_Half,
            __v2l.Coord_Space
        ) { }

    public Circle(
        float __x_center,
        float __y_center,
        float __Radius,
        CoordSpace __Coord_Space)
        : base(__x_center, __y_center, __Coord_Space) {

        _Radius = __Radius;
    }
}
