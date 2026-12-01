using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

public static class Draw_Shapes
{
    public static void Draw_Plus(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2 grid_pos,
        Coord_Type coord_type
    ) {
        Line_Vectors.Line_Vector L = new(
            new Vector2(grid_pos.X - Server_Settings.plus_lines_lengths/2f, grid_pos.X + Server_Settings.plus_lines_lengths/2f),
            new Vector2(grid_pos.Y - Server_Settings.plus_lines_lengths/2f, grid_pos.Y + Server_Settings.plus_lines_lengths/2f)
        );

        Draw_Line(sprite_batch, line_texture, L,                 coord_type);
        Draw_Line(sprite_batch, line_texture, L.Perpendicular(), coord_type);
    }

    public static void Draw_Line(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Line_Vectors.Line_Vector L,
        Coord_Type coord_type
    ) {
        Draw_Rectangle(
            sprite_batch,
            line_texture,
            L,
            Client_Settings.line_thickness,
            coord_type
        );
    }

    public static void Draw_Rectangle(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Line_Vectors.Line_Vector L,
        int width,
        Coord_Type coord_type
    ) {
        ArgumentNullException.ThrowIfNull(sprite_batch);
        ArgumentNullException.ThrowIfNull(line_texture);

        Vector2 top_left = new(
            L.Midpoint.X - width/2f,
            L.p1.Y
        );

        Rectangle rect = new(
            (int)top_left.Get_Coords(coord_type).X,
            (int)top_left.Get_Coords(coord_type).Y,
            width,
            (int)L.Length
        );

        sprite_batch.Draw(
              line_texture,
              rect,
              sourceRectangle: null,
              color: Color.White,
              rotation: L.Direction_Radians,
              origin: L.Midpoint.Get_Coords(Coord_Type.Respect_To_Global),
              effects: SpriteEffects.None,
              layerDepth: 0f
          );
    }
}
