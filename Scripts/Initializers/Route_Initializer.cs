using System;

using static elemio.Route_Struct;
using static elemio.Client_Settings;

namespace elemio;

internal static class Route_Initializer {
    internal static LineConfiguration Line_Configuration { get; private set; }

    internal static void Initialize() {
        Line_Configuration = new LineConfiguration(
            route_line_type,
            route_line_trim_buffer,
            route_line_dash_thickness,
            route_line_dash_length,
            route_line_dash_spacing
        );

        if (Building_Handler.Buildings.Count < 2)
            throw new InvalidOperationException(
                "A route requires at least two buildings."
            );

        Route route = new(
            Building_Handler.Buildings[0],
            Building_Handler.Buildings[1],
            Line_Configuration
        );
        Route_Handler.Initialize([route]);

        Caravan caravan = new(
            route.Building_A.Tile,
            route.Building_A.Icon.Team,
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
