using System;

namespace elemio;

internal static partial class Math_Helper {
    private static float? _PI_Over_180;
    internal static float PI_Over_180 {
        get {
            _PI_Over_180 ??= MathF.PI / 180f;
            return _PI_Over_180.Value;
        }
    }
    private static float? _PI_Over_180_Inverse;
    internal static float PI_Over_180_Inverse {
        get {
            _PI_Over_180_Inverse ??= 180f / MathF.PI;
            return _PI_Over_180_Inverse.Value;
        }
    }
    private static float? _PI2;
    internal static float PI2 {
        get {
            _PI2 ??= MathF.PI * 2f;
            return _PI2.Value;
        }
    }
    private static float? _PI_Over_2;
    internal static float PI_Over_2 {
        get {
            _PI_Over_2 ??= MathF.PI / 2f;
            return _PI_Over_2.Value;
        }
    }
    private static float? _PI_Over_4;
    internal static float PI_Over_4 {
        get {
            _PI_Over_4 ??= MathF.PI / 4f;
            return _PI_Over_4.Value;
        }
    }
}
