using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

internal static class Circle_Prebake {

    private static readonly Dictionary<int, Texture2D> Textures = [];

    internal static Texture2D GetTexture(float camera_pixel_radius) {
        int texture_diameter = Texture_Downscale_Handler.GetSourceTextureDiameter(
            camera_pixel_radius
        );

        if (
            Textures.TryGetValue(texture_diameter, out Texture2D texture)
            && !texture.IsDisposed
        )
            return texture;

        texture = CreateTexture(texture_diameter);
        Textures[texture_diameter] = texture;
        return texture;
    }

    internal static void Dispose() {
        foreach (Texture2D texture in Textures.Values)
            texture.Dispose();

        Textures.Clear();
    }

    private static Texture2D CreateTexture(int texture_diameter) {
        Texture2D texture = new(
            ShapeObject_Handler.Graphics_Device,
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
                float distance = MathF.Sqrt(
                    delta_x * delta_x
                    + delta_y * delta_y
                );
                float coverage = MathHelper.Clamp(
                    radius + 0.5f - distance,
                    0f,
                    1f
                );

                pixels[y * texture_diameter + x] =
                    Color.White * coverage;
            }
        }

        texture.SetData(pixels);
        return texture;
    }
}
