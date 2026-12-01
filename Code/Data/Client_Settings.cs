using Microsoft.Xna.Framework;

namespace elemio;

public static class Client_Settings
{
    // System
    public static bool fullscreen_mode = false;

    // Map
    public static Color Background_Color { get; set; } = Color.Black;
    public static Color map_gridline_color = Color.Gray;
    public const int map_gridline_length = 100;
    public const int map_gridline_thickness = 3;
}
