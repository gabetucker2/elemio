using System;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal sealed class Circle : ShapeObject {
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

    protected override void InvalidateCoords() {
        _Diameter = null;
        _Circumference = null;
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

    public Circle(Vector2Line v2l)
        : this(
            v2l.Center.V2.X,
            v2l.Center.V2.Y,
            v2l.Length_Half,
            v2l.Coord_Space
        ) { }

    public Circle(
        float x_center,
        float y_center,
        float __Radius,
        CoordSpace __Coord_Space)
        : base(x_center, y_center, __Coord_Space) {

        _Radius = __Radius;
    }
}
