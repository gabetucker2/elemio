using Microsoft.Xna.Framework;

namespace elemio;

internal static class Float_Functions_Extension {

    // Make it so when calculating a scalar from two points, it has fallbacks
    //   for when the points share X/Y values which would normally cause issues
    internal static float GetNormalizedSlope(Vector2 A, Vector2 B) {
        if (A.X == B.X) {
            return float.PositiveInfinity;
        }
        else if (A.Y == B.Y) {
            return 0f;
        }
        else {
            return (B.Y - A.Y) / (B.X - A.X);
        }
    }

    // Do both from two points
    internal static float GetInverseNormalizedSlope(Vector2 A, Vector2 B) =>
        GetNormalizedSlope(A, B).InverseNormalizedSlope();

    // 0 => A, 1 => B; outside is outside either of the two
    internal static float Lerp(float scalar, float f1, float f2) =>
        f1 + ((f2 - f1) * scalar);
}
