using Microsoft.Xna.Framework;
using System;
using static elemio.Camera_Handler;
using static elemio.Debug_Functions;
using static elemio.Direction_Struct;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Coord_Structs {
    internal static bool Equals(this Coords2 these_coords, Coords2 c_other) {

        ExceptionForIncongruentCoordSpace(these_coords, c_other);
        return Equals(these_coords, c_other.V2);
    }

    internal static bool Equals(this Coords2 these_coords, Vector2 v2_other) =>
        (these_coords.X.F == v2_other.X) && (these_coords.Y.F == v2_other.Y);

    internal static bool Equals(this Coords2 these_coords, float x_other, float y_other) =>
        Equals(these_coords, new Vector2(x_other, y_other));

    internal static bool Equals(this Coords2 these_coords, float other) =>
        Equals(these_coords, other, other);

    internal static Coords2 Plus(this Coords2 these_coords, Coords2 c_other) {

        ExceptionForIncongruentCoordSpace(these_coords, c_other);
        return Plus(these_coords, c_other.V2);
    }

    internal static Coords2 Plus(this Coords2 these_coords, Vector2 v2_other) =>
        new(
            these_coords.X.F + v2_other.X,
            these_coords.Y.F + v2_other.Y,
            these_coords.Coord_Space
        );

    internal static Coords2 Plus(this Coords2 these_coords, float x_other, float y_other) =>
        Plus(these_coords, new Vector2(x_other, y_other));

    internal static Coords2 Plus(this Coords2 these_coords, float other) =>
        Plus(these_coords, other, other);

    internal static Coords2 Minus(this Coords2 these_coords, Coords2 c_other) =>
        Plus(these_coords, Times(c_other, -1f));

    internal static Coords2 Minus(this Coords2 these_coords, Vector2 v2_other) =>
        Plus(these_coords, -v2_other);

    internal static Coords2 Minus(this Coords2 these_coords, float x_other, float y_other) =>
        Plus(these_coords, -new Vector2(x_other, y_other));

    internal static Coords2 Minus(this Coords2 these_coords, float other) =>
        Minus(these_coords, other, other);

    internal static Coords2 Times(this Coords2 these_coords, float mult) =>
        new(
            these_coords.X.F * mult,
            these_coords.Y.F * mult,
            these_coords.Coord_Space
        );

    internal static Coords2 Divide(this Coords2 these_coords, float divisor) =>
        Times(these_coords, 1f / divisor);

    internal static Coords2 Lerp(
        this Coords2 a,
        float alpha,
        Coords2 b) {

        ExceptionForIncongruentCoordSpace(a, b);
        return Lerp(a, alpha, b.V2);
    }

    internal static Coords2 Lerp(this Coords2 a, float alpha, Vector2 b) =>
        new(a.V2.Lerp(alpha, b), a.Coord_Space);

    internal static Coords2 Lerp(this Coords2 a, float alpha, float x_b, float y_b) =>
        Lerp(a, alpha, new Vector2(x_b, y_b));

    internal static Coords2 Lerp(this Coords2 a, float alpha, float b) =>
        Lerp(a, alpha, b, b);

    internal static Coords2 NewWithCoordSpace(
        this Coords2 these_coords,
        CoordSpace new_coord_space) {

        if (these_coords.Coord_Space != new_coord_space) {
            CoordSpace converted_coord_space;
            Vector2 coords_new;

            switch (these_coords.Coord_Space) {
                case CoordSpace.CameraSpace:
                    converted_coord_space = CoordSpace.GlobalSpace;
                    coords_new = these_coords.Global_Space;
                    break;
                case CoordSpace.GlobalSpace:
                    converted_coord_space = CoordSpace.CameraSpace;
                    coords_new = these_coords.Camera_Space;
                    break;
                default:
                    throw new Exception();
            }

            return new(
                coords_new,
                converted_coord_space
            );
        }

        return these_coords;
    }

    internal static Vector2 ToScreenVector2(this Coords2 coords) {
        Vector2 camera_coords = coords
            .NewWithCoordSpace(CoordSpace.CameraSpace)
            .V2;

        return new(
            camera_coords.X + Main_Camera.Camera_Rect.Width / 2f,
            Main_Camera.Camera_Rect.Height / 2f - camera_coords.Y
        );
    }

    internal static Coords2 RotateToD2(this Coords2 these_coords, Coords2 anchor, Direction2 direction_new) {

        ExceptionForIncongruentCoordSpace(these_coords, anchor);
        return new(
            these_coords.V2.RotateToD2(anchor.V2, direction_new),
            these_coords.Coord_Space
        );

    }

    internal static Coords2 RotateToRads(this Coords2 these_coords, Coords2 anchor, float theta_new)
        => these_coords.RotateToD2(anchor, new Direction2(theta_new, AngleType.Radian));

    internal static Coords2 RotateToDegs(this Coords2 these_coords, Coords2 anchor, float degs_new)
        => these_coords.RotateToD2(anchor, new Direction2(degs_new, AngleType.Degree));

    internal static Coords2 RotateByD2(this Coords2 these_coords, Coords2 anchor, Direction2 direction_offset)
        => these_coords.RotateToD2(
            anchor,
            new Direction2(these_coords.V2 - anchor.V2).RotateByD2(direction_offset)
        );

    internal static Coords2 RotateByRads(this Coords2 these_coords, Coords2 anchor, float rads_offset)
        => these_coords.RotateByD2(anchor, new Direction2(rads_offset, AngleType.Radian));

    internal static Coords2 RotateByDegs(this Coords2 these_coords, Coords2 anchor, float degs_offset)
        => these_coords.RotateByD2(anchor, new Direction2(degs_offset, AngleType.Degree));
}
