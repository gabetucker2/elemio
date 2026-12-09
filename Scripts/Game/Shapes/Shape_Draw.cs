using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;
using static elemio.Shape_Handler;
using static elemio.Math_Helper;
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

        float line_thickness = Lerp(
            alpha,
            0f,
            Client_Settings.line_indicator_thickness
        );
        float half_line_len = Lerp(alpha, 0f, Client_Settings.plus_lines_lengths / 2f);
        Vector2Line l_horiz = new(
            new Vector2(grid_coords2.X.F - half_line_len, grid_coords2.Y.F),
            new Vector2(grid_coords2.X.F + half_line_len, grid_coords2.Y.F),
            grid_coords2.Coord_Space
        );
        Vector2Line l_diag_1 = l_horiz.RotateToRads(PI_Over_4);
        Vector2Line l_diag_2 = l_diag_1.Perpendicular(0.5f);

        Rectangle r_diag_1 = new(
            l_diag_1,
            line_thickness
        );

        Rectangle r_diag_2 = new(
            l_diag_2,
            line_thickness
        );

        DrawRectangle(r_diag_1, color, Client_Settings.rounded_gridlines);
        DrawRectangle(r_diag_2, color, Client_Settings.rounded_gridlines);
    }

    internal static void DrawRectangle(
        Rectangle rectangle,
        Color color,
        bool rounded_bot_top = false
    ) {
        Texture2D pixel_texture = Shape_Initializer.Pixel_Texture;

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
        Texture2D circle_texture = Shape_Initializer.GetCircleTexture(camera_pixel_radius);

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
