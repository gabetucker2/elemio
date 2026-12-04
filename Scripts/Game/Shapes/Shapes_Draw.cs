using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;
using static elemio.Shape_Handler;
using static elemio.Shape_Structs;

namespace elemio;

internal static class Shapes_Draw {
    internal static void Draw_Plus(Coords2 grid_coords2) {
        float half_line_len = Server_Settings.plus_lines_lengths / 2f;
        Vector2Line L_Horiz = new(
            new Vector2(grid_coords2.X.F - half_line_len, grid_coords2.Y.F),
            new Vector2(grid_coords2.X.F + half_line_len, grid_coords2.Y.F),
            grid_coords2.Coord_Space
        );
        Vector2Line L_Vert = L_Horiz.Perpendicular(Server_Settings.alpha_midpoint);

        Shape_Structs.Rectangle R_Horiz = new(
            L_Horiz,
            Client_Settings.line_indicator_thickness
        );

        Shape_Structs.Rectangle R_Vert = new(
            L_Vert,
            Client_Settings.line_indicator_thickness
        );

        bool rounded = true; // !!! move to settings
        Draw_Rectangle(R_Horiz, rounded);
        Draw_Rectangle(R_Vert, rounded);
    }

    internal static void Draw_Rectangle(
        Shape_Structs.Rectangle R,
        bool rounded_bot_top = false
    ) {
        Texture2D pixel_texture = Shape_Initializer.Pixel_Texture;

        Vector2 center_screen = R.Center.To_Screen_Vector2();
        Vector2 direction = R.Shape.Direction.V2L.Delta_Unit_V2;
        Vector2 direction_screen = new(direction.X, -direction.Y);
        float rotation = MathF.Atan2(direction_screen.Y, direction_screen.X);

        Sprite_Batch.Draw(
            pixel_texture,
            center_screen,
            sourceRectangle: null,
            color: Client_Settings.line_indicator_color,
            rotation: rotation,
            origin: new Vector2(0.5f, 0.5f),
            scale: new Vector2(R.Height, R.Width),
            effects: SpriteEffects.None,
            layerDepth: 0f
        );

        if (rounded_bot_top) {
            Vector2 edge_offset = direction * R.Height_Half;

            Coords2 first_edge_midpoint = new(
                R.Center.V2 - edge_offset,
                R.Coord_Space
            );

            Coords2 second_edge_midpoint = new(
                R.Center.V2 + edge_offset,
                R.Coord_Space
            );

            Draw_Circle(new Circle(first_edge_midpoint, R.Width_Half));
            Draw_Circle(new Circle(second_edge_midpoint, R.Width_Half));
        }
    }

    internal static void Draw_Circle(Circle circle) {
        ArgumentOutOfRangeException.ThrowIfLessThan(circle.Radius, 0f);

        Texture2D circle_texture = Shape_Initializer.Get_Circle_Texture(circle);

        Vector2 center_screen = circle.Center.To_Screen_Vector2();

        Vector2 texture_origin = new(
            circle_texture.Width / 2f,
            circle_texture.Height / 2f
        );

        float diameter = circle.Diameter;
        Vector2 texture_scale = new(
            diameter / circle_texture.Width,
            diameter / circle_texture.Height
        );

        Sprite_Batch.Draw(
            circle_texture,
            center_screen,
            sourceRectangle: null,
            color: Color.White,
            rotation: 0f,
            origin: texture_origin,
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }
}
