using System;

using Microsoft.Xna.Framework;

namespace elemio;

public static class Math_Functions{

    // Make it so when calculating a scalar from two points, it has fallbacks
    //   for when the points share X/Y values which would normally cause issues
    public static float Normalize_Linear_From_Points(this float default_perpendicular, Vector2 p1, Vector2 p2) {
        if ((p1.X == p2.X && p1.Y == p2.Y)
            || p1.X == p2.X) {
            Console.WriteLine("Notice: Normalized linear scalar to 0.");
            return 0;
        }
        else if (p1.Y == p2.Y) {
            Console.WriteLine("Notice: Normalized linear scalar to infinity.");
            return float.PositiveInfinity;
        }
        else {
            return default_perpendicular;
        }
    }

    // 0 == start, 1 == end; outside is outside either of the two
    public static float LERP(float a, float start, float end) {
        return start + ((end - start) * a);
    }
    
    public static Vector2 LERP_Vector2(float a, Vector2 start, Vector2 end) {
        return new Vector2(
            LERP(a, start.X, end.X),
            LERP(a, start.Y, end.Y)
        );
    }

}
