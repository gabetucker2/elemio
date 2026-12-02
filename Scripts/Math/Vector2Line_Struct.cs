using Microsoft.Xna.Framework;
using System;

using static elemio.Vector2_Functions;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Vector2Line_Struct {
    internal struct Vector2Line {
        internal Coords2 c1;
        internal Coords2 c2;
        internal readonly Coord_Space_Enums Coord_Space => c1.Coord_Space;

        internal Vector2Line(Vector2 _v1, Vector2 _v2, Coord_Space_Enums _Coord_Space = Coord_Space_Enums.Agnostic_Space) {
            // Dangerous constructor: ensure agnostic Vector2Lines are deconstructed quickly
            c1 = new(_Coord_Space, _v1);
            c2 = new(_Coord_Space, _v2);
        }
        internal Vector2Line(Coords2 _c1, Coords2 _c2) {
            if (_c1.Coord_Space != _c2.Coord_Space) {
                throw new Exception("Incongruent _c1 and _c2 Coord_Space types passed into Vector2Line.");
            }
            c1 = _c1;
            c2 = _c2;
        }

        internal readonly Vector2 Delta => new(c2.X.F - c1.X.F, c2.Y.F - c1.Y.F);

        internal readonly float Length => MathF.Sqrt(MathF.Pow(Delta.X, 2f) + MathF.Pow(Delta.Y, 2f)); // a^2 + b^2 = c^2
        internal readonly Coords2 Midpoint => new(Coord_Space, new Vector2(c2.X.F - Delta.X/2f, c2.Y.F - Delta.Y/2f));
        internal readonly Coords2 Center => Midpoint;
        internal readonly float Normalized_Slope => Float_Functions.Get_Normalized_Slope(c1.V2, c2.V2);
        internal readonly float Normalized_Inverse_Slope => Float_Functions.Get_Inverse_Normalized_Slope(c1.V2, c2.V2);

        internal readonly Vector2 Direction_Unit_Vector => new(c2.X.F - c1.X.F, c2.Y.F - c1.Y.F);
        internal readonly float Direction_Radians => MathF.Atan2(Direction_Unit_Vector.X, Direction_Unit_Vector.Y);
        internal readonly float Direction_Degrees => MathHelper.ToDegrees(Direction_Radians);

    }

    internal static Vector2Line Perpendicular(this Vector2Line vl, float? _lateral_X = null) {

        // Null _lateral_X defaults to midpoint of vector line
        float lateral_X;
        if (_lateral_X is null) {
            lateral_X = vl.Length / 2f;
        }
        else {
            lateral_X = (float)_lateral_X;
        }

        // Create c3 ("x=0 point"), such that c3 ∩ x=0, and <-c1,c3-> ⊥ <-c1,c2->
        // Two-point form of a line: y - y_1 = m(x - x_1)
        // y_3 - y_1 = m_inv(0 - x_1)
        // => y_3 = -m_inv(x_1) + y_1
        Vector2 c3 = new(
            0f,
            -vl.Normalized_Inverse_Slope * vl.c1.X.F + vl.c1.Y.F
        );

        // Create c4 ("new point on vl"), such that c4 ∩ <-c1,c2->, and is calculated from lateral_X using LERP
        Vector2 c4 = LERP_Vector2(lateral_X, vl.c1.V2, vl.c2.V2);

        // Calculate the distance from c1 to c4, which can be applied to offset c3 the same amount
        //   so the perpendicular line is positioned with respect to lateral_X
        Vector2 delta_Translation = c4 - vl.c1.V2;

        // Create c5 ("lateral translation of c3"), such that <-c3,c5-> ∥ <-c1,c2->, and <-c4,c5-> ⊥ <-c1,c2->
        Vector2 c5 = new(
            c3.X + delta_Translation.X,
            c3.Y + delta_Translation.Y
        );

        // Turn into Vector2Line
        return new Vector2Line(c4, c5, vl.Coord_Space);
    }

    internal static string To_String(this Vector2Line vl, string procedural_note = "") {
        return Debug_Functions.Struct_To_String(vl, procedural_note);
    }

}
