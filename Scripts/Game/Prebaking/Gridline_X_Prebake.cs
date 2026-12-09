using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

internal static class Gridline_X_Prebake {

    private const float Diagonal_Component = 0.70710678118f;

    private static readonly Dictionary<int, Texture2D> Textures = [];

    internal static float World_Diameter =>
        Client_Settings.plus_lines_lengths * Diagonal_Component
        + Client_Settings.line_indicator_thickness;

    internal static void PrebakeDefault() {
        float default_camera_scale =
            1f / Client_Settings.camera_distance_default;

        _ = GetTexture(
            World_Diameter * default_camera_scale / 2f
        );
    }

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
        float world_diameter = World_Diameter;
        float world_units_per_pixel = world_diameter / texture_diameter;
        float source_center = texture_diameter / 2f;
        float half_line_length = Client_Settings.plus_lines_lengths / 2f;
        float line_radius = Client_Settings.line_indicator_thickness / 2f;
        Vector2 first_direction = new(
            Diagonal_Component,
            Diagonal_Component
        );
        Vector2 second_direction = new(
            -Diagonal_Component,
            Diagonal_Component
        );

        for (int y = 0; y < texture_diameter; y++) {
            for (int x = 0; x < texture_diameter; x++) {
                Vector2 point = new(
                    (x + 0.5f - source_center) * world_units_per_pixel,
                    (y + 0.5f - source_center) * world_units_per_pixel
                );
                float signed_distance = MathF.Min(
                    GetDistanceToLineSegment(
                        point,
                        first_direction,
                        half_line_length
                    ) - line_radius,
                    GetDistanceToLineSegment(
                        point,
                        second_direction,
                        half_line_length
                    ) - line_radius
                );
                float coverage = MathHelper.Clamp(
                    (
                        world_units_per_pixel / 2f
                        - signed_distance
                    ) / world_units_per_pixel,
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

    private static float GetDistanceToLineSegment(
        Vector2 point,
        Vector2 direction,
        float half_line_length) {

        float projection = Vector2.Dot(point, direction);

        if (projection < -half_line_length)
            projection = -half_line_length;
        else if (projection > half_line_length)
            projection = half_line_length;

        return Vector2.Distance(
            point,
            direction * projection
        );
    }

}
