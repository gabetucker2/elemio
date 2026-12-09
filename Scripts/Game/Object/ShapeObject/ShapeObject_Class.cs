using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Edge_Struct;
using static elemio.Direction_Struct;

namespace elemio;

internal class ShapeObject : IShapeObject {
    private readonly List<ShapeObject> _Children = [];

    private Coords2 _Center;
    internal Coords2 Center {
        get => _Center;
        set {
            _Center = value;
            InvalidateHierarchy();
        }
    }

    private Direction2 _Direction;
    internal Direction2 Direction {
        get => _Direction;
        set {
            _Direction = value;
            InvalidateHierarchy();
        }
    }

    private Edge? _Center_Vert;
    internal Edge Center_Vert {
        get {
            _Center_Vert ??= new(Center, Direction);
            return _Center_Vert.Value;
        }
    }

    private Edge? _Center_Horiz;
    internal Edge Center_Horiz {
        get {
            _Center_Horiz ??= new(Center, Direction.Perpendicular());
            return _Center_Horiz.Value;
        }
    }

    internal CoordSpace Coord_Space => Center.Coord_Space;
    internal ShapeObject Parent { get; private set; }
    internal IReadOnlyList<ShapeObject> Children => _Children;

    protected ShapeObject(
        Coords2 __Center,
        Direction2? __Direction = null)
        : this(
            __Center.V2.X,
            __Center.V2.Y,
            __Center.Coord_Space,
            __Direction
        ) { }

    protected ShapeObject(
        Vector2 __Center,
        CoordSpace __Coord_Space,
        Direction2? __Direction = null)
        : this(
            __Center.X,
            __Center.Y,
            __Coord_Space,
            __Direction
        ) { }

    protected ShapeObject(
        Coords1 x_center,
        Coords1 y_center,
        CoordSpace __Coord_Space,
        Direction2? __Direction = null)
        : this(
            x_center.F,
            y_center.F,
            __Coord_Space,
            __Direction
        ) { }

    protected ShapeObject(
        float x_center,
        float y_center,
        CoordSpace __Coord_Space,
        Direction2? __Direction = null) {

        _Center = new(x_center, y_center, __Coord_Space);
        _Direction = __Direction ?? Server_Settings.Default_Direction;
    }

    internal void AddChild(ShapeObject child) {
        ArgumentNullException.ThrowIfNull(child);

        if (ReferenceEquals(this, child))
            throw new InvalidOperationException("A ShapeObject cannot be its own child");

        for (ShapeObject ancestor = this; ancestor is not null; ancestor = ancestor.Parent) {
            if (ReferenceEquals(ancestor, child))
                throw new InvalidOperationException("Adding this child would cause recursivity");
        }

        if (ReferenceEquals(child.Parent, this))
            return;

        child.Parent?.RemoveChild(child);
        child.Parent = this;
        _Children.Add(child);
        child.InvalidateHierarchy();
    }

    internal bool RemoveChild(ShapeObject child) {
        ArgumentNullException.ThrowIfNull(child);

        if (!_Children.Remove(child))
            return false;

        child.Parent = null;
        child.InvalidateHierarchy();
        return true;
    }

    private void InvalidateHierarchy() {
        InvalidateCoords();

        foreach (ShapeObject child in _Children)
            child.InvalidateHierarchy();
    }

    protected virtual void InvalidateCoords() { }

    Coords2 IShapeObject.Center => Center;
    Direction2 IShapeObject.Direction => Direction;
    CoordSpace IShapeObject.Coord_Space => Coord_Space;
}
