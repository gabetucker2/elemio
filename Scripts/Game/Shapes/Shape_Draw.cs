using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Coord_Structs;
using static elemio.Shape_Handler;
using static elemio.Float_Functions_Extension;

namespace elemio;

internal static class Shape_Draw {

    internal static void DrawX(Coords2 grid_coords2, float alpha) {
        ArgumentOutOfRangeException.ThrowIfLessThan(alpha, 0f);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(alpha, 1f);

        Vector3 background_color = Client_Settings.Color_Background.ToVector3();
        Vector3 line_indicator_color = Client_Settings.Color_Line_Indicator.ToVector3();
        Color color = new(
            Lerp(alpha, background_color.X, line_indicator_color.X),
            Lerp(alpha, background_color.Y, line_indicator_color.Y),
            Lerp(alpha, background_color.Z, line_indicator_color.Z)
        );

        if (alpha == 0f)
            return;

        float camera_scale = Texture_Downscale_Handler.GetCameraScale(
            grid_coords2.Coord_Space
        );
        float camera_pixel_diameter =
            Gridline_X_Prebake.World_Diameter * camera_scale;
        Texture2D texture = Gridline_X_Prebake.GetTexture(
            camera_pixel_diameter / 2f
        );
        float texture_scale =
            camera_pixel_diameter / texture.Width * alpha;

        Sprite_Batch.Draw(
            texture,
            grid_coords2.ToScreenVector2(),
            sourceRectangle: null,
            color: color,
            rotation: 0f,
            origin: new Vector2(texture.Width / 2f, texture.Height / 2f),
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }

    internal static void DrawRectangle(
        Rectangle rectangle,
        Color color,
        bool rounded_bot_top = false
    ) {
        Texture2D pixel_texture = Pixel_Prebake.Texture;

        Vector2 center_screen = rectangle.Center.ToScreenVector2();
        float camera_scale = Texture_Downscale_Handler.GetCameraScale(rectangle.Coord_Space);
        Vector2 direction = rectangle.Direction.Delta;
        Vector2 direction_screen = new(direction.X, -direction.Y);
        float rotation = MathF.Atan2(direction_screen.Y, direction_screen.X);

        Sprite_Batch.Draw(
            pixel_texture,
            center_screen,
            sourceRectangle: null,
            color: color,
            rotation: rotation,
            origin: new Vector2(0.5f, 0.5f),
            scale: new Vector2(
                rectangle.Height * camera_scale,
                rectangle.Width * camera_scale
            ),
            effects: SpriteEffects.None,
            layerDepth: 0f
        );

        if (rounded_bot_top) {
            Vector2 edge_offset = direction * rectangle.Height_Half;

            Coords2 first_edge_midpoint = new(
                rectangle.Center.V2 - edge_offset,
                rectangle.Coord_Space
            );

            Coords2 second_edge_midpoint = new(
                rectangle.Center.V2 + edge_offset,
                rectangle.Coord_Space
            );

            DrawCircle(new Circle(first_edge_midpoint, rectangle.Width_Half), color);
            DrawCircle(new Circle(second_edge_midpoint, rectangle.Width_Half), color);
        }
    }

    internal static void DrawCircle(Circle circle, Color color) {
        ArgumentOutOfRangeException.ThrowIfLessThan(circle.Radius, 0f);

        float camera_pixel_radius = Texture_Downscale_Handler.GetCameraPixelRadius(
            circle.Radius,
            circle.Coord_Space
        );
        Texture2D circle_texture = Circle_Prebake.GetTexture(camera_pixel_radius);

        Vector2 center_screen = circle.Center.ToScreenVector2();

        Vector2 texture_origin = new(
            circle_texture.Width / 2f,
            circle_texture.Height / 2f
        );

        float texture_downscale = Texture_Downscale_Handler.GetTextureScale(
            camera_pixel_radius,
            circle_texture.Width
        );
        Vector2 texture_scale = new(texture_downscale);

        Sprite_Batch.Draw(
            circle_texture,
            center_screen,
            sourceRectangle: null,
            color: color,
            rotation: 0f,
            origin: texture_origin,
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }
}
