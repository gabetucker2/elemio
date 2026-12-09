using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Debug_Functions;
using static elemio.Direction_Struct;
using static elemio.Edge_Struct;

namespace elemio;

internal static partial class Vector2Line_Struct {
    internal static void DrawDashedLine(
        this Vector2Line line,
        float thickness,
        float dash_length,
        float dash_spacing,
        Color color) {

        if (dash_length == 0f) {
            line.DrawDottedLine(thickness, dash_spacing, color);
            return;
        }

        if (dash_spacing == 0f) {
            line.DrawSolidLine(thickness, color);
            return;
        }

        ShapeObject_Draw.DrawDashedLine(
            line,
            thickness,
            dash_length,
            dash_spacing,
            color
        );
    }

    internal static void DrawDottedLine(
        this Vector2Line line,
        float thickness,
        float dot_spacing,
        Color color) =>
        ShapeObject_Draw.DrawDottedLine(
            line,
            thickness,
            dot_spacing,
            color
        );

    internal static void DrawSolidLine(
        this Vector2Line line,
        float thickness,
        Color color) =>
        ShapeObject_Draw.DrawRectangle(
            new Rectangle(line, thickness),
            color,
            rounded_bot_top: true
        );

    internal static Coords2 ProjectAlphaToCoords2(this Vector2Line v2l, float alpha) =>
        new(v2l.A.V2.Lerp(alpha, v2l.B.V2), v2l.Coord_Space);

    internal static Coords2 ProjectAlphaToCoords2(this Vector2Line v2l, Coords1 alpha) {

        ExceptionForIncongruentCoordSpace(v2l.Coord_Space, alpha.Coord_Space);
        return v2l.ProjectAlphaToCoords2(alpha.F);
    }

    internal static Coords2 Lerp(this Vector2Line v2ll, float alpha) =>
        v2ll.ProjectAlphaToCoords2(alpha);

    internal static Vector2Line Perpendicular(
        this Vector2Line v2l,
        float alpha = Server_Settings.line_default_alpha_perpendicular) =>
        v2l.RotateByRads(Math_Helper.PI_Over_2, alpha);

    internal static Coords2 Extrude(this Vector2Line line, float units) {
        float norm_factor = line.Length_Inverse;
        return new(
            line.A.X.F + line.Delta.X * norm_factor * units,
            line.A.Y.F + line.Delta.Y * norm_factor * units,
            line.Coord_Space
        );
    }

    internal static Vector2Line RotateToD2(
        this Vector2Line v2l,
        Direction2 direction_new,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2l.RotateToD2(direction_new, v2l.ProjectAlphaToCoords2(alpha));

    internal static Vector2Line RotateToD2(
        this Vector2Line v2l,
        Direction2 direction_new,
        Coords2 anchor) =>
        v2l.RotateByD2(
            new Direction2(direction_new.Theta - v2l.Direction.Theta),
            anchor
        );

    internal static Vector2Line RotateToRads(
        this Vector2Line v2l,
        float theta_new,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2l.RotateToD2(new Direction2(theta_new, AngleType.Radian), alpha);

    internal static Vector2Line RotateToRads(
        this Vector2Line v2l,
        float theta_new,
        Coords2 anchor) =>
        v2l.RotateToD2(new Direction2(theta_new, AngleType.Radian), anchor);

    internal static Vector2Line RotateToDegs(
        this Vector2Line v2l,
        float degs_new,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2l.RotateToD2(new Direction2(degs_new, AngleType.Degree), alpha);

    internal static Vector2Line RotateToDegs(
        this Vector2Line v2l,
        float degs_new,
        Coords2 anchor) =>
        v2l.RotateToD2(new Direction2(degs_new, AngleType.Degree), anchor);

    internal static Vector2Line RotateByD2(
        this Vector2Line v2l,
        Direction2 direction_offset,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2l.RotateByD2(direction_offset, v2l.ProjectAlphaToCoords2(alpha));

    internal static Vector2Line RotateByD2(
        this Vector2Line v2l,
        Direction2 direction_offset,
        Coords2 anchor) {

        ExceptionForIncongruentCoordSpace(v2l.Coord_Space, anchor.Coord_Space);
        return new(
            v2l.A.V2.RotateByD2(anchor.V2, direction_offset),
            v2l.B.V2.RotateByD2(anchor.V2, direction_offset),
            v2l.Coord_Space
        );
    }

    internal static Vector2Line RotateByRads(
        this Vector2Line v2l,
        float rads_offset,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2l.RotateByD2(new Direction2(rads_offset, AngleType.Radian), alpha);

    internal static Vector2Line RotateByRads(
        this Vector2Line v2l,
        float rads_offset,
        Coords2 anchor) =>
        v2l.RotateByD2(new Direction2(rads_offset, AngleType.Radian), anchor);

    internal static Vector2Line RotateByDegs(
        this Vector2Line v2l,
        float degs_offset,
        float alpha = Server_Settings.line_default_alpha_anchor) =>
        v2l.RotateByD2(new Direction2(degs_offset, AngleType.Degree), alpha);

    internal static Vector2Line RotateByDegs(
        this Vector2Line v2l,
        float degs_offset,
        Coords2 anchor) =>
        v2l.RotateByD2(new Direction2(degs_offset, AngleType.Degree), anchor);
}
