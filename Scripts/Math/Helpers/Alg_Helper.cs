using System;

internal static partial class Math_Helper {
    internal static float Hypotenuse(float a, float b) => MathF.Sqrt(MathF.Pow(a,2f) + MathF.Pow(b,2f));
}
