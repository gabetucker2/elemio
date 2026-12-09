using System;
using System.Collections.Generic;
using System.Linq;

using static elemio.Route_Struct;
using static elemio.Client_Settings;

namespace elemio;

internal static class Route_Initializer {
    internal static LineConfiguration Line_Configuration { get; private set; }

    internal static void Initialize() {
        Line_Configuration = new LineConfiguration(
            route_line_type,
            route_line_shrink_buffer,
            route_line_dash_thickness,
            route_line_dash_length,
            route_line_dash_spacing
        );

        List<Building> green_buildings = Building_Handler.Buildings
            .Where(building =>
                building.Icon.Team.Name == Teams_Initializer.Green_Team.Name
            )
            .Take(2)
            .ToList();

        if (green_buildings.Count < 2)
            throw new InvalidOperationException(
                "A route requires at least two Green team buildings."
            );

        Route route = new(
            green_buildings[0],
            green_buildings[1],
            Line_Configuration
        );
        Route_Handler.Initialize([route]);

        Caravan caravan = new(
            route.Building_A.Tile,
            Teams_Initializer.Green_Team,
            direction: route.Line.Direction,
            route_line: route.Line
        );

        Caravan_Handler.Initialize([caravan]);
    }

    internal static void Uninitialize() {
        Caravan_Handler.Uninitialize();
        Route_Handler.Uninitialize();
        Line_Configuration = default;
    }
}
