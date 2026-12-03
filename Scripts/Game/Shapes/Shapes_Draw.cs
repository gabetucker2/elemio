using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;
using static elemio.Shape_Handler;

namespace elemio;

internal static class Shapes_Draw {
    internal static void Draw_Plus(
        Texture2D line_texture,
        Coords2 grid_coords2
    ) {
        float half_line_len = Server_Settings.plus_lines_lengths / 2f;
        Vector2Line L_Horiz = new(
            new Vector2(grid_coords2.X.F - half_line_len, grid_coords2.Y.F),
            new Vector2(grid_coords2.X.F + half_line_len, grid_coords2.Y.F),
            grid_coords2.Coord_Space
        );
        Vector2Line L_Vert = L_Horiz.Perpendicular(Server_Settings.alpha_midpoint);

        Draw_Line(line_texture, L_Horiz);
        Draw_Line(line_texture, L_Vert);

        Debug_Functions.Print(L_Horiz.To_String("Horizontal line"));
        Debug_Functions.Print(L_Vert.To_String("Vertical line"));
    }

    internal static void Draw_Line( // !!! round line corners with mini circles optional setting
        Texture2D line_texture,
        Vector2Line L
    ) {
        Draw_Rectangle(
            line_texture,
            L,
            Client_Settings.line_indicator_thickness
        );
    }

    internal static void Draw_Rectangle(
        Texture2D line_texture,
        Vector2Line L,
        int width
    ) {
        ArgumentNullException.ThrowIfNull(line_texture);

        Vector2 c1_screen = L.A.To_Screen_Vector2();
        Vector2 c2_screen = L.B.To_Screen_Vector2();
        Vector2 line_delta_screen = c2_screen - c1_screen;
        Vector2 line_center_screen = (c1_screen + c2_screen) / 2f;

        Vector2 texture_origin = new(
            line_texture.Width / 2f,
            line_texture.Height / 2f
        );

        Vector2 texture_scale = new(
            line_delta_screen.Length() / line_texture.Width,
            width / (float)line_texture.Height
        );

        Sprite_Batch.Draw(
            line_texture,
            line_center_screen,
            sourceRectangle: null,
            color: Color.White,
            rotation: MathF.Atan2(line_delta_screen.Y, line_delta_screen.X),
            origin: texture_origin,
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }

    internal static void Draw_Circle(
        Coords2 midpoint,
        float radius
    ) {
        if (radius < 0f)
            throw new ArgumentOutOfRangeException(nameof(radius));

        Texture2D circle_texture = Shape_Initializer.Circle_Texture;

        Vector2 midpoint_screen = midpoint.To_Screen_Vector2();

        Vector2 texture_origin = new(
            circle_texture.Width / 2f,
            circle_texture.Height / 2f
        );

        float diameter = radius * 2f;
        Vector2 texture_scale = new(
            diameter / circle_texture.Width,
            diameter / circle_texture.Height
        );

        Sprite_Batch.Draw(
            circle_texture,
            midpoint_screen,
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
