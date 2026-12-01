using System;

public class Math_Structs
{
	public static struct VectorR(Vector2 _p1, Vector2 _p2)
    {
        public Vector2 p1 = _p1;
        public Vector2 p2 = _p2;

        public float m {
            get => ((p2.Y - p1.Y) / (p2.X - p1.X)).Normalize_Linear_From_Points(p1, p2);
            set;
        }

        public Vector2 Direction_Unit_Vector {
            get => new Vector2(p2.X - p1.X, p2.Y - p1.Y);
            set;
        }

        public float Direction_Radians {
            get => MathF.Atan2(Direction_Unit_Vector.X, Direction_Unit_Vector.Y);
            set;
        }

        public float Direction_Degrees {
            get => MathHelper.ToDegrees(Direction_Radians);
            set;
        }

        public VectorR Perpendicular {
            get {

                float m_inv() {
                    return (-1 / m).Normalize_Linear_From_Points(p1, p2);
                }

                // Create p3 (assumed to intersect x=0) such that <-p1,p3-> ⊥ <-p1,p2->

                // Two-point form of a line: y - y_1 = m(x - x_1)
                    // => y_3 - y_1 = m_inv(0 - x_1)
                    // => y_3 = -m_inv(x_1) + y_1
                Vector2 p3() {
                    return new Vector2(0f, -m_inv()*p1.X + p1.Y)
                }

                return VectorR(p1, p3());
            }
            set;
        }
    }
}
