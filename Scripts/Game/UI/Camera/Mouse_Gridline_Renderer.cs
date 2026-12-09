using System;
using System.Collections.Generic;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Mouse_Gridline_Renderer {

    private static readonly HashSet<(int X, int Y)> _Enabled_Tiles = [];

    internal static bool IsTileEnabled(CoordsTile tile) =>
        _Enabled_Tiles.Contains((tile.X, tile.Y));

    // !!! streamline with hardline coordinate functions, integrate with building possible positions
    internal static void Render() {

        _Enabled_Tiles.Clear();

        Coords2 mouse_position = Mouse_Handler.GetPosition(CoordSpace.GlobalSpace);
        float render_radius = Client_Settings.mouse_gridline_render_radius;
        float render_radius_squared = render_radius * render_radius;
        float grid_spacing = Server_Settings.gridline_point_spacing;
        float variance_radius = Server_Settings.building_variance_radius;

        int minimum_grid_y = (int)MathF.Ceiling(
            (mouse_position.Y.F - render_radius) / grid_spacing - variance_radius
        );
        int maximum_grid_y = (int)MathF.Floor(
            (mouse_position.Y.F + render_radius) / grid_spacing + variance_radius
        );

        for (int grid_y = minimum_grid_y; grid_y <= maximum_grid_y; grid_y++) {
            float row_x_offset = CoordsTile.GetRowXOffset(grid_y);
            int minimum_grid_x = (int)MathF.Ceiling(
                (mouse_position.X.F - render_radius) / grid_spacing
                - row_x_offset
                - variance_radius
            );
            int maximum_grid_x = (int)MathF.Floor(
                (mouse_position.X.F + render_radius) / grid_spacing
                - row_x_offset
                + variance_radius
            );

            for (int grid_x = minimum_grid_x; grid_x <= maximum_grid_x; grid_x++) {
                CoordsTile grid_tile = new(grid_x, grid_y);
                Coords2 grid_position = grid_tile.Coords2;

                float x_distance = grid_position.X.F - mouse_position.X.F;
                float y_distance = grid_position.Y.F - mouse_position.Y.F;
                float distance_squared = x_distance * x_distance + y_distance * y_distance;

                if (distance_squared > render_radius_squared)
                    continue;

                _Enabled_Tiles.Add((grid_x, grid_y));

                if (!Building_Handler.HasBuildingAt(grid_tile)) {
                    float alpha = 1f - MathF.Sqrt(distance_squared) / render_radius;

                    ShapeObject_Draw.DrawX(
                        grid_position,
                        alpha
                    );
                }
            }
        }
    }
}
