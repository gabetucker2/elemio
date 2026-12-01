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
        Coord_Type coord_type = Coord_Type.Respect_To_Camera
    ) {
        //Draw_Line(sprite_batch, line_texture, grid_pos, coord_type, vertical: false);
        //Draw_Line(sprite_batch, line_texture, grid_pos, coord_type, vertical: true);
    }

    public static void Draw_Line(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2 from,
        Vector2 to,
        Coord_Type coord_type = Coord_Type.Respect_To_Camera
    ) {
        Draw_Rectangle(
            sprite_batch,
            line_texture,
            from,
            to,
            Client_Settings.map_gridline_thickness,
            Client_Settings.map_gridline_length,
            coord_type
        );
    }

    public static void Draw_Rectangle(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2 from,
        Vector2 to,
        int width,
        int height,
        Coord_Type coord_type = Coord_Type.Respect_To_Camera
    ) {
        ArgumentNullException.ThrowIfNull(sprite_batch);
        ArgumentNullException.ThrowIfNull(line_texture);

        // Do "from - to"
        // Slope_Get_X_From_Y

        float m = (from.Y - to.Y) / (from.X - to.X);
        float m_inv = -1 / m;

        float rot_degrees = 3; // !!!

        // !!! ensure width is with respect to direction

        Vector2 center = Math_Functions.LERP_Vector2(0.5f, from, to);
        Vector2 top_left = ;

        Rectangle rect = new(
            (int)top_left.Get_Coords(coord_type).X,
            (int)top_left.Get_Coords(coord_type).Y,
            width,
            height
        );

        sprite_batch.Draw(
              line_texture,
              rect,
              sourceRectangle: null,
              color: Color.White,
              rotation: MathHelper.ToRadians(rot_degrees),
              origin: center.Get_Coords(Coord_Type.Respect_To_Global),
              effects: SpriteEffects.None,
              layerDepth: 0f
          );
    }
}
