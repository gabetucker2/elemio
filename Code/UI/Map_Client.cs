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
        ArgumentNullException.ThrowIfNull(
            _graphics_device,
            "Map_Client.Initialize must run before Map_Client.Update."
        );

        _origin_line_texture?.Dispose();
        _origin_line_texture = new Texture2D(_graphics_device, 1, 1);
        _origin_line_texture.SetData([Client_Settings.line_indicator_color]);
    }

    public static void Draw(SpriteBatch sprite_batch)
    {
        ArgumentNullException.ThrowIfNull(sprite_batch);
        ArgumentNullException.ThrowIfNull(
            _origin_line_texture,
            "Map_Client.Update must run before Map_Client.Draw."
        );

        foreach (Vector2 grid_pos in Map_Client_Data.render_grids_at)
        {
            Draw_Shapes.Draw_Plus(
                sprite_batch,
                _origin_line_texture,
                grid_pos,
                Coord_Type.Respect_To_Camera
            );
        }
    }

    public static void Dispose()
    {
        _origin_line_texture?.Dispose();
        _origin_line_texture = null;
        _graphics_device = null;
    }
}
