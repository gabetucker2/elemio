using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Line_Vectors;

namespace elemio;

public static class Draw_Shapes
{
    public static void Draw_Plus(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2 grid_pos,
        Coord_Type coord_type
    ) {
        VectorLine L_Horiz = new(
            new Vector2(grid_pos.X - Server_Settings.plus_lines_lengths/2f, grid_pos.Y),
            new Vector2(grid_pos.X + Server_Settings.plus_lines_lengths/2f, grid_pos.Y)
        );
        VectorLine L_Vert = L_Horiz.Perpendicular(0.5f);

        Draw_Line(sprite_batch, line_texture, L_Horiz, coord_type);
        Draw_Line(sprite_batch, line_texture, L_Vert,  coord_type);

        Debug_Functions.Print(L_Horiz.To_String("Horizontal line"));
        Debug_Functions.Print(L_Vert. To_String("Vertical line"  ));
    }

    public static void Draw_Line(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        VectorLine L,
        Coord_Type coord_type
    ) {
        Draw_Rectangle(
            sprite_batch,
            line_texture,
            L,
            Client_Settings.line_indicator_thickness,
            coord_type
        );
    }

    public static void Draw_Rectangle(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        VectorLine L,
        int width,
        Coord_Type coord_type
    ) {
        ArgumentNullException.ThrowIfNull(sprite_batch);
        ArgumentNullException.ThrowIfNull(line_texture);

        Vector2 top_left = L.p1.Extrude_Normalized(width, L.Perpendicular());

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
