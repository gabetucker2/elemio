using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Coord_Structs;
using static elemio.ShapeObject_Handler;
using static elemio.Float_Functions_Extension;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static class ShapeObject_Draw {

    internal static void DrawDashedLine(
        Vector2Line line,
        float thickness,
        float dash_length,
        float space_length,
        Color color) {

        if (!float.IsFinite(thickness) || thickness < 0f)
            throw new ArgumentOutOfRangeException(nameof(thickness));

        if (!float.IsFinite(dash_length) || dash_length < 0f)
            throw new ArgumentOutOfRangeException(nameof(dash_length));

        if (!float.IsFinite(space_length) || space_length < 0f)
            throw new ArgumentOutOfRangeException(nameof(space_length));

        if (dash_length == 0f && space_length == 0f)
            throw new ArgumentException(
                "Dash length and space length cannot both be zero."
            );

        if (line.Length == 0f || thickness == 0f)
            return;

        float pattern_length = dash_length + space_length;
        int dash_count = (int)MathF.Floor(
            (line.Length + space_length) / pattern_length
        );

        if (dash_count == 0)
            return;

        float dashed_length =
            dash_count * dash_length
            + (dash_count - 1) * space_length;
        float centered_start = (line.Length - dashed_length) / 2f;

        for (int i = 0; i < dash_count; i++) {
            float dash_start_distance =
                centered_start + i * pattern_length;
            Coords2 dash_start = line.Extrude(dash_start_distance);
            Coords2 dash_end = line.Extrude(
                dash_start_distance + dash_length
            );

            DrawRectangle(
                new Rectangle(
                    new Vector2Line(dash_start, dash_end),
                    thickness
                ),
                color,
                rounded_bot_top: true
            );
        }
    }

    internal static void DrawDottedLine(
        Vector2Line line,
        float thickness,
        float space_length,
        Color color) =>
        DrawDashedLine(
            line,
            thickness,
            dash_length: 0f,
            space_length,
            color
        );

    internal static void DrawX(Coords2 grid_coords2, float alpha) {
        ArgumentOutOfRangeException.ThrowIfLessThan(alpha, 0f);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(alpha, 1f);

        Vector3 background_color =
            Scene_Handler.Active_Scene.Color_Background.ToVector3();
        Vector3 line_indicator_color =
            Scene_Handler.Active_Scene.Color_Neutral_Dull.ToVector3();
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
        if (rectangle.Height == 0f) {
            if (!rounded_bot_top)
                throw new ArgumentException(
                    "A zero-length rectangle must be rounded.",
                    nameof(rectangle)
                );

            DrawCircle(
                new Circle(rectangle.Center, rectangle.Width_Half),
                color
            );
            return;
        }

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
