using Microsoft.Xna.Framework;
using System;
using System.Drawing.Text;
using static elemio.Vector2_Functions;

namespace elemio;

public static class Line_Vectors
{
    public struct VectorLine(Vector2 _p1, Vector2 _p2)
    {
        public Vector2 p1 = _p1;
        public Vector2 p2 = _p2;
        public readonly Vector2 Delta => new(p2.X - p1.X, p2.Y - p1.Y);

        public readonly float Length => MathF.Sqrt(MathF.Pow(Delta.X,2f) + MathF.Pow(Delta.Y, 2f)); // a^2 + b^2 = c^2
        public readonly Vector2 Midpoint => new(p2.X - Delta.X, p2.Y - Delta.Y);
        public readonly float Normalized_Slope => Float_Functions.Get_Normalized_Slope(p1, p2);
        public readonly float Normalized_Inverse_Slope => Float_Functions.Get_Inverse_Normalized_Slope(p1, p2);

        public readonly Vector2 Direction_Unit_Vector => new(p2.X - p1.X, p2.Y - p1.Y);
        public readonly float Direction_Radians => MathF.Atan2(Direction_Unit_Vector.X, Direction_Unit_Vector.Y);
        public readonly float Direction_Degrees => MathHelper.ToDegrees(Direction_Radians);
    }

    public static VectorLine Perpendicular(this VectorLine vl, float? _lateral_X = null) {

        // Null _lateral_X defaults to midpoint of vector line
        float lateral_X;
        if (_lateral_X is null) {
            lateral_X = vl.Length / 2f;
        } else {
            lateral_X = (float)_lateral_X;
        }

        // Create p3 ("x=0 point"), such that p3 ∩ x=0, and <-p1,p3-> ⊥ <-p1,p2->
        // Two-point form of a line: y - y_1 = m(x - x_1)
            // y_3 - y_1 = m_inv(0 - x_1)
            // => y_3 = -m_inv(x_1) + y_1
        Vector2 p3 = new(
            0f,
            -vl.Normalized_Inverse_Slope*vl.p1.X + vl.p1.Y
        );

        // Create p4 ("new point on vl"), such that p4 ∩ <-p1,p2->, and is calculated from lateral_X using LERP
        Vector2 p4 = LERP_Vector2(lateral_X, vl.p1, vl.p2);

        // Calculate the distance from p1 to p4, which can be applied to offset p3 the same amount
        //   so the perpendicular line is positioned with respect to lateral_X
        Vector2 delta_Translation = p4 - vl.p1;

        // Create p5 ("lateral translation of p3"), such that <-p3,p5-> ∥ <-p1,p2->, and <-p4,p5-> ⊥ <-p1,p2->
        Vector2 p5 = new(
            p3.X + delta_Translation.X,
            p3.Y + delta_Translation.Y
        );

        // Turn into VectorLine
        return new VectorLine(p4, p5);
    }

    public static string To_String(this VectorLine vl, string procedural_note = "") {
        return Debug_Functions.Struct_To_String(vl, procedural_note);
    }

}
