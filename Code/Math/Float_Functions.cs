using System;

using Microsoft.Xna.Framework;

namespace elemio;

public static class Float_Functions{

    // Make it so when calculating a scalar from two points, it has fallbacks
    //   for when the points share X/Y values which would normally cause issues
    public static float Get_Normalized_Slope(Vector2 p1, Vector2 p2) {
        if ((p1.X == p2.X && p1.Y == p2.Y)
            || p1.X == p2.X) {
            Console.WriteLine("Notice: Normalized linear scalar to 0.");
            return 0f;
        }
        else if (p1.Y == p2.Y) {
            Console.WriteLine("Notice: Normalized linear scalar to infinity.");
            return float.PositiveInfinity;
        }
        else {
            return (p2.Y - p1.Y) / (p2.X - p1.X);
        }
    }

    // Make it so when you inverse a slope calculated from two points,
    //   it converts 0 to infinity and vice versa safely before inversing
    //   the slope itself.
    public static float Inverse_Normalized_Slope(this float normalized_Slope) {
        if (normalized_Slope == 0f) {
            return float.PositiveInfinity;
        } else if (normalized_Slope == float.PositiveInfinity) {
            return 0f;
        } else {
            return -1f/normalized_Slope; // Inverse
        }
    }

    // Do both from two points
    public static float Get_Inverse_Normalized_Slope(Vector2 p1, Vector2 p2) {
        return Get_Normalized_Slope(p1, p2).Inverse_Normalized_Slope();
    }

    // 0 == p1, 1 == p2; outside is outside either of the two
    public static float LERP(float scalar, float v1, float v2) {
        return v1 + ((v2 - v1) * scalar);
    }
}
