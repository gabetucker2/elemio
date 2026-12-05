using Microsoft.Xna.Framework;

namespace elemio;

internal static class Float_Functions_Extension {

    // Make it so when calculating a scalar from two points, it has fallbacks
    //   for when the points share X/Y values which would normally cause issues
    internal static float GetNormalizedSlope(Vector2 p1, Vector2 p2) {
        if (p1.X == p2.X) {
            return float.PositiveInfinity;
        }
        else if (p1.Y == p2.Y) {
            return 0f;
        }
        else {
            return (p2.Y - p1.Y) / (p2.X - p1.X);
        }
    }

    // Do both from two points
    internal static float GetInverseNormalizedSlope(Vector2 p1, Vector2 p2) =>
        GetNormalizedSlope(p1, p2).InverseNormalizedSlope();

    // 0 == p1, 1 == p2; outside is outside either of the two
    internal static float Lerp(float scalar, float f1, float f2) =>
        f1 + ((f2 - f1) * scalar);
}
