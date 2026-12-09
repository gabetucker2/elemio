using static elemio.Route_Struct;

namespace elemio;

internal static class Route_Draw {
    internal static void Draw() {
        foreach (Route route in Route_Handler.Routes) {
            if (route.Line.Length == 0f)
                continue;

            LineConfiguration configuration = route.Line_Configuration;
            Microsoft.Xna.Framework.Color color =
                Scene_Handler.Active_Scene.Color_Neutral_Dull;

            switch (configuration.Line_Type) {
                case LineType.Solid:
                    route.Line.DrawSolidLine(configuration.Thickness, color);
                    break;
                case LineType.Dashed:
                    route.Line.DrawDashedLine(
                        configuration.Thickness,
                        configuration.Dash_Length,
                        configuration.Dash_Spacing,
                        color
                    );
                    break;
                case LineType.Dotted:
                    route.Line.DrawDottedLine(
                        configuration.Thickness,
                        configuration.Dash_Spacing,
                        color
                    );
                    break;
                default:
                    throw new System.ArgumentOutOfRangeException(
                        nameof(configuration.Line_Type)
                    );
            }
        }
    }
}
