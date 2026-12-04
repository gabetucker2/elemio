using static elemio.Coord_Structs;

namespace elemio;

internal static class Map_Client {
    internal static void Update() {
        // Draw grids
        foreach (Coords2 grid_coords2 in Map_Client_Data.render_grids_at) {
            Shapes_Draw.Draw_Plus(grid_coords2);
        }
    }
}
