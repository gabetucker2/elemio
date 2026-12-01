using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

public static class Map_Client
{
    // !!! review all below, AI wrote all of it

    private static GraphicsDevice _graphics_device;
    private static Texture2D _origin_line_texture; // !!! needs to be centralized with all textures

    public static void Initialize(GraphicsDevice graphics_device)
    {
        ArgumentNullException.ThrowIfNull(graphics_device);

        _graphics_device = graphics_device;
    }

    public static void Update()
    {
        if (_graphics_device is null)
            throw new InvalidOperationException("Map_Client.Initialize must run before Map_Client.Update.");

        _origin_line_texture?.Dispose();
        _origin_line_texture = new Texture2D(_graphics_device, 1, 1);
        _origin_line_texture.SetData([Client_Settings.map_gridline_color]);
    }

    public static void Draw(SpriteBatch sprite_batch)
    {
        ArgumentNullException.ThrowIfNull(sprite_batch);

        if (_origin_line_texture is null)
            throw new InvalidOperationException("Map_Client.Update must run before Map_Client.Draw.");

        foreach (Vector2 grid_pos in Map_Client_Data.render_grids_at)
        {
            Vector2 render_coords_init = grid_pos.Coords_To_Cam(); // !!! Need better functions for these
            Vector2 render_coords_centered =
                new Vector2(render_coords_init.X - Client_Settings.map_gridline_length/2,
                            render_coords_init.Y - Client_Settings.map_gridline_thickness/2);
            Rectangle destination = new(
                (int)render_coords_centered.X,
                (int)render_coords_centered.Y,
                Client_Settings.map_gridline_length,
                Client_Settings.map_gridline_thickness
            );
            sprite_batch.Draw(_origin_line_texture, destination, Color.White);
        }
    }

    public static void Dispose()
    {
        _origin_line_texture?.Dispose();
        _origin_line_texture = null;
        _graphics_device = null;
    }
}
