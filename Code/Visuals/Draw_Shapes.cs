using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

public static class Draw_Shapes
{
    public static void Draw_Line(
        SpriteBatch sprite_batch,
        Texture2D line_texture,
        Vector2 grid_pos,
        Coord_Type coord_type = Coord_Type.Respect_To_Camera
    ) {
        ArgumentNullException.ThrowIfNull(sprite_batch);
        ArgumentNullException.ThrowIfNull(line_texture);

        Vector2 render_coords = grid_pos.Get_Coords(coord_type) - new Vector2(
            Client_Settings.map_gridline_length / 2f,
            Client_Settings.map_gridline_thickness / 2f
        );

        Rectangle destination = new(
            (int)render_coords.X,
            (int)render_coords.Y,
            Client_Settings.map_gridline_length,
            Client_Settings.map_gridline_thickness
        );
        
        sprite_batch.Draw(line_texture, destination, Color.White);
    }
}
