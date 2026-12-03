using Microsoft.Xna.Framework.Graphics;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Map_Client {
    private static Texture2D _origin_line_texture; // !!! needs to be centralized with all textures

    internal static void Initialize() {
        _origin_line_texture?.Dispose();
        _origin_line_texture = new Texture2D(Shape_Handler.Graphics_Device, 1, 1);
        _origin_line_texture.SetData([Client_Settings.line_indicator_color]);
    }

    internal static void Update() {
        // Draw grids
        foreach (Coords2 grid_coords2 in Map_Client_Data.render_grids_at) {
            Shapes_Draw.Draw_Plus(
                _origin_line_texture,
                grid_coords2
            );
        }
    }

    internal static void Dispose() {
        _origin_line_texture?.Dispose();
        _origin_line_texture = null;
    }
}
