using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Shape_Handler;
using static elemio.Shape_Structs;

namespace elemio;

// !!! Need review, AI-written, break into separate functions and better integrate
internal static class Shape_Initializer {
    private static Texture2D _Pixel_Texture;
    internal static Texture2D Pixel_Texture {
        get {
            if (_Pixel_Texture is null || _Pixel_Texture.IsDisposed) {
                throw new InvalidOperationException(
                    "Shape_Initializer.Initialize must run before drawing shapes."
                );
            }

            return _Pixel_Texture;
        }
    }

    private static readonly Dictionary<int, Texture2D> Circle_Textures = [];

    internal static void Initialize() {
        Dispose();

        _Pixel_Texture = new Texture2D(Graphics_Device, 1, 1);
        _Pixel_Texture.SetData([Color.White]);
    }

    internal static void Dispose() {
        _Pixel_Texture?.Dispose();
        _Pixel_Texture = null;

        foreach (Texture2D circle_texture in Circle_Textures.Values)
            circle_texture.Dispose();

        Circle_Textures.Clear();
    }

    internal static Texture2D Get_Circle_Texture(Circle circle) {
        ArgumentOutOfRangeException.ThrowIfLessThan(circle.Diameter, 0f);

        int texture_diameter = Math.Max(1, (int)MathF.Ceiling(circle.Diameter));

        if (
            Circle_Textures.TryGetValue(texture_diameter, out Texture2D circle_texture)
            && !circle_texture.IsDisposed
        ) {
            return circle_texture;
        }

        circle_texture = Create_Circle_Texture(texture_diameter);
        Circle_Textures[texture_diameter] = circle_texture;
        return circle_texture;
    }

    private static Texture2D Create_Circle_Texture(int texture_diameter) {
        Texture2D circle_texture = new(
            Graphics_Device,
            texture_diameter,
            texture_diameter
        );

        Color[] pixels = new Color[texture_diameter * texture_diameter];
        float center = (texture_diameter - 1f) / 2f;
        float radius = texture_diameter / 2f;

        for (int y = 0; y < texture_diameter; y++) {
            for (int x = 0; x < texture_diameter; x++) {
                float delta_x = x - center;
                float delta_y = y - center;
                float distance = MathF.Sqrt((delta_x * delta_x) + (delta_y * delta_y));
                float coverage = MathHelper.Clamp(radius + 0.5f - distance, 0f, 1f);

                pixels[(y * texture_diameter) + x] = Color.White * coverage;
            }
        }

        circle_texture.SetData(pixels);
        return circle_texture;
    }
}
