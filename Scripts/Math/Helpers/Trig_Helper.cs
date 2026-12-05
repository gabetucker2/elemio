using System;

internal static partial class Math_Helper {
    private static float? _PI_Over_180;
    private static float PI_Over_180 {
        get {
            _PI_Over_180 ??= MathF.PI / 180f;
            return _PI_Over_180.Value;
        }
    }
    private static float? _PI_Over_180_Inverse;
    private static float PI_Over_180_Inverse {
        get {
            _PI_Over_180_Inverse ??= 180f / MathF.PI;
            return _PI_Over_180_Inverse.Value;
        }
    }
    private static float? _PI2;
    private static float PI2 {
        get {
            _PI2 ??= MathF.PI * 2f;
            return _PI2.Value;
        }
    }

    // rads = degs * π/180
    internal static float DegsToRads(this float degs) => degs * PI_Over_180;

    // degs ∈ [0, 360)
    internal static float WrapDegs(this float degs) => ((degs % 360f) + 360f) % 360f;

    // degs = rads * 180/π
    internal static float RadsToDegs(this float rads) => rads * PI_Over_180_Inverse;

    // rads ∈ [0, 2π)
    internal static float WrapRads(this float rads) => ((rads % PI2) + PI2) % PI2;
}
