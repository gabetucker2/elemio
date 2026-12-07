using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;

namespace elemio;

internal static class Vector2_Methods_Extension {

    internal static Vector2 Plus(this Vector2 these_v2, Vector2 v2_other) =>
        these_v2 + v2_other;

    internal static Vector2 Plus(this Vector2 these_v2, float x_other, float y_other) =>
        Plus(these_v2, new Vector2(x_other, y_other));

    internal static Vector2 Plus(this Vector2 these_v2, float other) =>
        Plus(these_v2, other, other);

    internal static Vector2 Minus(this Vector2 these_v2, Vector2 v2_other) =>
        these_v2 - v2_other;

    internal static Vector2 Minus(this Vector2 these_v2, float x_other, float y_other) =>
        Minus(these_v2, new Vector2(x_other, y_other));

    internal static Vector2 Minus(this Vector2 these_v2, float other) =>
        Minus(these_v2, other, other);

    // Linear interpolation between two points
    // Scaling factor 0 => p1, 1 => p2, 2 => p2 + delta, etc
    internal static Vector2 Lerp(this Vector2 a, float alpha, Vector2 b)
        => new(
            Float_Functions_Extension.Lerp(alpha, a.X, b.X),
            Float_Functions_Extension.Lerp(alpha, a.Y, b.Y)
        );

    internal static Vector2 Lerp(this Vector2 a, float alpha, float x_b, float y_b) =>
        Lerp(a, alpha, new Vector2(x_b, y_b));

    // Extrude, IMPORTANTLY, is a normalized version of lerping
    //   such that length of <-from,towards-> is <-from,new-> with length 1
    internal static Vector2 Extrude(this Vector2 from, float units, Vector2 towards) {
        Vector2 delta = towards - from;
        float norm_factor = 1f / delta.Length();
        return new(
            from.X + delta.X*norm_factor*units,
            from.Y + delta.Y*norm_factor*units
        );
    }

    internal static Vector2 Extrude(this Vector2 from, float units, float x_towards, float y_towards) =>
        Extrude(from, units, new Vector2(x_towards, y_towards));

    internal static Vector2 Extrude(this Vector2 from, float units, Direction2 direction)
        => new(
            from.X + direction.Delta.X * units,
            from.Y + direction.Delta.Y * units
        );

    internal static Coords2 ToCoords2(this Vector2 v2, CoordSpace coord_space)
        => new(v2, coord_space);

    internal static Vector2 ProjectAlphaToVector2(this Vector2 v2, float alpha) =>
        Vector2.Zero.Lerp(alpha, v2);

    internal static Vector2 RotateToD2(
        this Vector2 v2,
        Direction2 direction_new,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2.RotateToD2(v2.ProjectAlphaToVector2(alpha), direction_new);

    internal static Vector2 RotateToD2(this Vector2 v2, Vector2 anchor, Direction2 direction_new) {

        float delta_len = (v2 - anchor).Length();
        return new(
            anchor.X + direction_new.Delta.X * delta_len,
            anchor.Y + direction_new.Delta.Y * delta_len
        );
    }

    internal static Vector2 RotateToRads(
        this Vector2 v2,
        float theta_new,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2.RotateToD2(new Direction2(theta_new, AngleType.Radian), alpha);

    internal static Vector2 RotateToRads(this Vector2 v2, Vector2 anchor, float theta_new)
        => v2.RotateToD2(anchor, new Direction2(theta_new, AngleType.Radian));

    internal static Vector2 RotateToDegs(
        this Vector2 v2,
        float degs_new,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2.RotateToD2(new Direction2(degs_new, AngleType.Degree), alpha);

    internal static Vector2 RotateToDegs(this Vector2 v2, Vector2 anchor, float degs_new)
        => v2.RotateToD2(anchor, new Direction2(degs_new, AngleType.Degree));

    internal static Vector2 RotateByD2(
        this Vector2 v2,
        Direction2 direction_offset,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2.RotateByD2(v2.ProjectAlphaToVector2(alpha), direction_offset);

    internal static Vector2 RotateByD2(this Vector2 v2, Vector2 anchor, Direction2 direction_offset)
        => v2.RotateToD2(anchor, new Direction2(v2 - anchor).RotateByD2(direction_offset));

    internal static Vector2 RotateByRads(
        this Vector2 v2,
        float rads_offset,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2.RotateByD2(new Direction2(rads_offset, AngleType.Radian), alpha);

    internal static Vector2 RotateByRads(this Vector2 v2, Vector2 anchor, float rads_offset)
        => v2.RotateByD2(anchor, new Direction2(rads_offset, AngleType.Radian));

    internal static Vector2 RotateByDegs(
        this Vector2 v2,
        float degs_offset,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2.RotateByD2(new Direction2(degs_offset, AngleType.Degree), alpha);

    internal static Vector2 RotateByDegs(this Vector2 v2, Vector2 anchor, float degs_offset)
        => v2.RotateByD2(anchor, new Direction2(degs_offset, AngleType.Degree));

}
