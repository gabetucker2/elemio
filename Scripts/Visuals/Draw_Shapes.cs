using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Draw_Shapes {
    internal static void Draw_Plus(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Coords2 grid_coords2
    ) {
        float half_line_len = Server_Settings.plus_lines_lengths / 2f;
        Vector2Line L_Horiz = new(
            new Vector2(grid_coords2.X.F - half_line_len, grid_coords2.Y.F),
            new Vector2(grid_coords2.X.F + half_line_len, grid_coords2.Y.F),
            grid_coords2.Coord_Space
        );
        Vector2Line L_Vert = L_Horiz.Perpendicular(0.5f);

        Draw_Line(sprite_batch, line_texture, L_Horiz);
        Draw_Line(sprite_batch, line_texture, L_Vert);

        Debug_Functions.Print(L_Horiz.To_String("Horizontal line"));
        Debug_Functions.Print(L_Vert.To_String("Vertical line"));
    }

    internal static void Draw_Line( // !!! round line corners with mini circles
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2Line L
    ) {
        Draw_Rectangle(
            sprite_batch,
            line_texture,
            L,
            Client_Settings.line_indicator_thickness
        );
    }

    internal static void Draw_Rectangle(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2Line L,
        int width
    ) {
        ArgumentNullException.ThrowIfNull(sprite_batch);
        ArgumentNullException.ThrowIfNull(line_texture);

        Vector2 c1_camera = L.C1
            .To_Space_As_New(Coord_Space_Enums.Camera_Space)
            .To_Vector2();

        Vector2 c2_camera = L.C2
            .To_Space_As_New(Coord_Space_Enums.Camera_Space)
            .To_Vector2();

        Vector2 line_delta_camera = c2_camera - c1_camera;
        Vector2 line_center_camera = (c1_camera + c2_camera) / 2f;

        Vector2 viewport_center = new(
            Camera_Handler.Main_Camera.Camera_Rect.Width / 2f,
            Camera_Handler.Main_Camera.Camera_Rect.Height / 2f
        );

        Vector2 texture_origin = new(
            line_texture.Width / 2f,
            line_texture.Height / 2f
        );

        Vector2 texture_scale = new(
            line_delta_camera.Length() / line_texture.Width,
            width / (float)line_texture.Height
        );

        sprite_batch.Draw(
            line_texture,
            line_center_camera + viewport_center,
            sourceRectangle: null,
            color: Color.White,
            rotation: MathF.Atan2(line_delta_camera.Y, line_delta_camera.X),
            origin: texture_origin,
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }
}
