using System;
using Microsoft.Xna.Framework;

namespace elemio;

internal static partial class Math_Helper {
    internal static float Hypotenuse(float a, float b) => MathF.Sqrt(MathF.Pow(a, 2f) + MathF.Pow(b, 2f));
    internal static float Hypotenuse(Vector2 pos) => Hypotenuse(pos.X, pos.Y);
}
