using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;

namespace elemio;

internal abstract class Shape : IShape {
    private readonly List<Shape> _Children = [];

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

    internal CoordSpace Coord_Space => Center.Coord_Space;
    internal Shape Parent { get; private set; }
    internal IReadOnlyList<Shape> Children => _Children;

    protected Shape(
        Coords2 __Center,
        Direction2? __Direction = null)
        : this(
            __Center.V2.X,
            __Center.V2.Y,
            __Center.Coord_Space,
            __Direction
        ) { }

    protected Shape(
        Vector2 __Center,
        CoordSpace __Coord_Space,
        Direction2? __Direction = null)
        : this(
            __Center.X,
            __Center.Y,
            __Coord_Space,
            __Direction
        ) { }

    protected Shape(
        Coords1 __x_center,
        Coords1 __y_center,
        CoordSpace __Coord_Space,
        Direction2? __Direction = null)
        : this(
            __x_center.F,
            __y_center.F,
            __Coord_Space,
            __Direction
        ) { }

    protected Shape(
        float __x_center,
        float __y_center,
        CoordSpace __Coord_Space,
        Direction2? __Direction = null) {

        _Center = new(__x_center, __y_center, __Coord_Space);
        _Direction = __Direction ?? Server_Settings.Default_Direction;
    }

    internal void AddChild(Shape child) {
        ArgumentNullException.ThrowIfNull(child);

        if (ReferenceEquals(this, child))
            throw new InvalidOperationException("A Shape cannot be its own child");

        for (Shape ancestor = this; ancestor is not null; ancestor = ancestor.Parent) {
            if (ReferenceEquals(ancestor, child))
                throw new InvalidOperationException("Adding this child would be recursive");
        }

        if (ReferenceEquals(child.Parent, this))
            return;

        child.Parent?.RemoveChild(child);
        child.Parent = this;
        _Children.Add(child);
        child.InvalidateHierarchy();
    }

    internal bool RemoveChild(Shape child) {
        ArgumentNullException.ThrowIfNull(child);

        if (!_Children.Remove(child))
            return false;

        child.Parent = null;
        child.InvalidateHierarchy();
        return true;
    }

    private void InvalidateHierarchy() {
        InvalidateCoords();

        foreach (Shape child in _Children)
            child.InvalidateHierarchy();
    }

    protected abstract void InvalidateCoords();

    Coords2 IShape.Center => Center;
    Direction2 IShape.Direction => Direction;
    CoordSpace IShape.Coord_Space => Coord_Space;
}
