using Microsoft.Xna.Framework;
using System;

namespace elemio;

public static class Line_Vectors
{
    public struct Line_Vector(Vector2 _p1, Vector2 _p2)
    {
        public Vector2 p1 = _p1;
        public Vector2 p2 = _p2;
        public readonly Vector2 Delta_Ps => new(p2.X - p1.X, p2.Y - p1.Y);

        public readonly float Length => MathF.Sqrt(MathF.Pow(Delta_Ps.X,2f) + MathF.Pow(Delta_Ps.Y, 2f)); // a^2 + b^2 = c^2
        public readonly Vector2 Midpoint => new(p2.X - Delta_Ps.X, p2.Y - Delta_Ps.Y);
        public readonly float Normalized_Slope => Float_Functions.Get_Normalized_Slope(p1, p2);
        public readonly float Normalized_Inverse_Slope => Float_Functions.Get_Inverse_Normalized_Slope(p1, p2);

        public readonly Vector2 Direction_Unit_Vector => new(p2.X - p1.X, p2.Y - p1.Y);
        public readonly float Direction_Radians => MathF.Atan2(Direction_Unit_Vector.X, Direction_Unit_Vector.Y);
        public readonly float Direction_Degrees => MathHelper.ToDegrees(Direction_Radians);
    }

    public static Line_Vector Perpendicular(this Line_Vector line_Vector) {

        // Create p3 (assumed to intersect x=0) such that <-p1,p3-> ⊥ <-p1,p2->
        // Two-point form of a line: y - y_1 = m(x - x_1)
        // y_3 - y_1 = m_inv(0 - x_1)
            // => y_3 = -m_inv(x_1) + y_1
        Vector2 p3 = new(0f, -line_Vector.Normalized_Inverse_Slope*line_Vector.p1.X + line_Vector.p1.Y);

        return new Line_Vector(
            line_Vector.p1,
            line_Vector.p1.Extrude(line_Vector.Length, p3)
        );
    }
}
