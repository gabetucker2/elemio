using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Edge_Struct;

namespace elemio;

internal static partial class Vector2Line_Struct {
    internal static Coords2 Lerp(this Vector2Line v2ll, float alpha) =>
        v2ll.A.Lerp(alpha, v2ll.A);

    internal static Vector2Line Perpendicular(
        this Vector2Line v2l,
        float alpha = Server_Settings.line_default_alpha_perpendicular) {

        // Translate alpha from 1D to a 2D coordinate
        Coords2 alpha_coords = alpha.ProjectAlphaToCoords2(v2l);

        // Create C3 such that <-A,C3-> ⊥ <-A,B-> and <-A,C3-> ∩ alpha_coords
        Coords2 c3 = new(
            alpha_coords.V2 + v2l.Delta_Inverse,
            v2l.Coord_Space
        );

        // return <-A,C3->
        return new(v2l.A, c3);
    }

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
        
        new(
            v2l.A,
            new(
                v2l.A.V2 + v2l.B.V2.RotateToD2(v2l.A.V2, direction_new),
                v2l.Coord_Space
            )
        );

    internal static Vector2Line RotateToRads(this Vector2Line v2l, float theta_new)
        => v2l.RotateToD2(new Direction2(theta_new, AngleType.Radian));

    internal static Vector2Line RotateToDegs(this Vector2Line v2l, float degs_new)
        => v2l.RotateToD2(new Direction2(degs_new, AngleType.Degree));

    internal static Vector2Line RotateByD2(this Vector2Line v2l, Direction2 direction_offset)
        => v2l.RotateToD2(v2l.Direction.RotateByD2(direction_offset));

    internal static Vector2Line RotateByRads(this Vector2Line v2l, float rads_offset)
        => v2l.RotateByD2(new Direction2(rads_offset, AngleType.Radian));

    internal static Vector2Line RotateByDegs(this Vector2Line v2l, float degs_offset)
        => v2l.RotateByD2(new Direction2(degs_offset, AngleType.Degree));

    // anchor Coord2 and float alpha methods for rotating about an anchor, and have anchor default midpoint - fix
}
