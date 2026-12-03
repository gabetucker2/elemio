using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Shape_Handler;

namespace elemio;

// !!! Need review, AI-written
internal static class Shape_Initializer {
    private const int Circle_Texture_Diameter = 256;

    private static Texture2D _Circle_Texture;
    internal static Texture2D Circle_Texture {
        get {
            if (_Circle_Texture is null || _Circle_Texture.IsDisposed) {
                throw new InvalidOperationException(
                    "Shape_Initializer.Initialize must run before drawing circles."
                );
            }

            return _Circle_Texture;
        }
    }

    internal static void Initialize() {
        Dispose();
        _Circle_Texture = Create_Circle_Texture();
    }

    internal static void Dispose() {
        _Circle_Texture?.Dispose();
        _Circle_Texture = null;
    }

    private static Texture2D Create_Circle_Texture() {
        Texture2D circle_texture = new(
            Graphics_Device,
            Circle_Texture_Diameter,
            Circle_Texture_Diameter
        );

        Color[] pixels = new Color[Circle_Texture_Diameter * Circle_Texture_Diameter];
        float center = (Circle_Texture_Diameter - 1f) / 2f;
        float radius = (Circle_Texture_Diameter / 2f) - 1f;

        for (int y = 0; y < Circle_Texture_Diameter; y++) {
            for (int x = 0; x < Circle_Texture_Diameter; x++) {
                float delta_x = x - center;
                float delta_y = y - center;
                float distance = MathF.Sqrt((delta_x * delta_x) + (delta_y * delta_y));
                float coverage = MathHelper.Clamp(radius + 0.5f - distance, 0f, 1f);

                pixels[(y * Circle_Texture_Diameter) + x] = Color.White * coverage;
            }
        }

        circle_texture.SetData(pixels);
        return circle_texture;
    }
}
