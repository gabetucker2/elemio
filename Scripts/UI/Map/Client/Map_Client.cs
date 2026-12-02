using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

public static class Map_Client {

    private static GraphicsDevice _graphics_device;
    private static Texture2D _origin_line_texture; // !!! needs to be centralized with all textures

    internal static void Initialize(GraphicsDevice graphics_device) {
        ArgumentNullException.ThrowIfNull(graphics_device);

        _graphics_device = graphics_device;

        _origin_line_texture?.Dispose();
        _origin_line_texture = new Texture2D(_graphics_device, 1, 1);
        _origin_line_texture.SetData([Client_Settings.line_indicator_color]);
    }

    internal static void Update(SpriteBatch sprite_batch) {
        ArgumentNullException.ThrowIfNull(sprite_batch);

        // Draw grids
        foreach (Vector2 grid_pos in Map_Client_Data.render_grids_at) {
            Draw_Shapes.Draw_Plus(
                sprite_batch,
                _origin_line_texture,
                grid_pos,
                Coord_Space_Enums.Camera_Space
            );
        }
    }

    internal static void Dispose() {
        _origin_line_texture?.Dispose();
        _origin_line_texture = null;
        _graphics_device = null;
    }
}
