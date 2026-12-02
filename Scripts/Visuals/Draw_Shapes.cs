using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;

namespace elemio;

public static class Draw_Shapes {
    public static void Draw_Plus(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2 grid_pos,
        Coord_Space_Enums Coord_Space
    ) {
        Vector2Line L_Horiz = new(
            new Vector2(grid_pos.X - Server_Settings.plus_lines_lengths / 2f, grid_pos.Y),
            new Vector2(grid_pos.X + Server_Settings.plus_lines_lengths / 2f, grid_pos.Y),
            Coord_Space
        );
        Vector2Line L_Vert = L_Horiz.Perpendicular(0.5f);

        Draw_Line(sprite_batch, line_texture, L_Horiz, Coord_Space);
        Draw_Line(sprite_batch, line_texture, L_Vert, Coord_Space);

        Debug_Functions.Print(L_Horiz.To_String("Horizontal line"));
        Debug_Functions.Print(L_Vert.To_String("Vertical line"));
    }

    internal static void Draw_Line(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2Line L,
        Coord_Space_Enums Coord_Space
    ) {
        Draw_Rectangle(
            sprite_batch,
            line_texture,
            L,
            Client_Settings.line_indicator_thickness,
            Coord_Space
        );
    }

    internal static void Draw_Rectangle(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2Line L,
        int width,
        Coord_Space_Enums Coord_Space
    ) {
        ArgumentNullException.ThrowIfNull(sprite_batch);
        ArgumentNullException.ThrowIfNull(line_texture);

        Shape_Structs.Rectangle rect = new(
            Coord_Space,
            L.Center,
            width,
            (int)L.Length
        );

        sprite_batch.Draw(
              line_texture,
              rect.To_Xna_Rect(),
              sourceRectangle: null,
              color: Color.White,
              rotation: L.Direction_Radians,
              origin: L.Center.To_Vector2(),
              effects: SpriteEffects.None,
              layerDepth: 0f
          );
    }
}
