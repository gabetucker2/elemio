using System;

internal static class Math_Helper
{
    private static float? _PI_Over_180;
    internal static float PI_Over_180 {
        get {
            _PI_Over_180??= MathF.PI / 180f;
            return _PI_Over_180.Value;
        }
    }
}
