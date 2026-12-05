using Microsoft.Xna.Framework;

namespace elemio;

internal static class Client_Settings {
    // System
    internal static bool fullscreen_mode = false;

    // UI/Map
    internal static Color Background_Color = Color.Black;
    internal static Color line_indicator_color = Color.Gray;
    internal const int line_indicator_thickness = 5;
    internal const bool rounded_gridlines = true;

    // Debugging
    internal static bool enable_Debug_Messages = false;
    internal const bool limit_Debug_Message_Repeats = true;
    internal const int max_Debug_Message_Repeats = 5;
    internal const bool print_Essential_Debug_Only = false;

    // Controls
    //internal const Keys camera_Move = Keys. // !!!

}
