using static elemio.Coord_Structs;

namespace elemio;

internal static partial class Vector2Line_Struct {
    internal static Coords2 Lerp(this Vector2Line v2l, float alpha) =>
        v2l.A.Lerp(alpha, v2l.A);

    internal static Vector2Line Perpendicular(
        this Vector2Line v2l,
        float? alpha = null) {

        // Translate alpha from 1D to a 2D coordinate
        float alpha_1d = alpha ?? Server_Settings.perp_line_default_alpha;
        Coords2 alpha_coords = alpha_1d.ProjectAlphaToCoords2(v2l);

        // Create C3 such that <-A,C3-> ⊥ <-A,B-> and <-A,C3-> ∩ alpha_coords
        Coords2 c3 = new(
            alpha_coords.V2 + v2l.Delta_Inverse_V2,
            v2l.Coord_Space
        );

        // return <-A,C3->
        return new(v2l.A, c3);
    }

    internal static Coords2 Extrude(this Vector2Line line, float units) {
        float norm_factor = line.Length_Inverse;
        return new(
            line.A.X.F + line.Delta_V2.X * norm_factor * units,
            line.A.Y.F + line.Delta_V2.Y * norm_factor * units,
            line.Coord_Space
        );
    }
}
