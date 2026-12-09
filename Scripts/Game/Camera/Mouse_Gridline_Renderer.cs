using System;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Mouse_Gridline_Renderer {

    // !!! streamline with hardline coordinate functions, integrate with building possible positions
    internal static void Render() {

        Coords2 mouse_position = Mouse_Handler.GetPosition(CoordSpace.GlobalSpace);
        float render_radius = Client_Settings.mouse_gridline_render_radius;
        float render_radius_squared = render_radius * render_radius;
        float grid_spacing = Server_Settings.gridline_point_spacing;

        int minimum_grid_x = (int)MathF.Ceiling((mouse_position.X.F - render_radius) / grid_spacing);
        int maximum_grid_x = (int)MathF.Floor((mouse_position.X.F + render_radius) / grid_spacing);
        int minimum_grid_y = (int)MathF.Ceiling((mouse_position.Y.F - render_radius) / grid_spacing);
        int maximum_grid_y = (int)MathF.Floor((mouse_position.Y.F + render_radius) / grid_spacing);

        for (int grid_y = minimum_grid_y; grid_y <= maximum_grid_y; grid_y++) {
            for (int grid_x = minimum_grid_x; grid_x <= maximum_grid_x; grid_x++) {
                CoordsTile grid_tile = new(grid_x, grid_y);

                if (Building_Handler.HasBuildingAt(grid_tile))
                    continue;

                Coords2 grid_position = new(
                    grid_x * grid_spacing,
                    grid_y * grid_spacing,
                    CoordSpace.GlobalSpace
                );

                float x_distance = grid_position.X.F - mouse_position.X.F;
                float y_distance = grid_position.Y.F - mouse_position.Y.F;

                if (x_distance * x_distance + y_distance * y_distance <= render_radius_squared)
                    Shape_Draw.DrawX(grid_position, Client_Settings.line_indicator_color);
            }
        }
    }
}
