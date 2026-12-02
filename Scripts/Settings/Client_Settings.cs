using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace elemio;

public static class Client_Settings {
    // System
    public static bool fullscreen_mode = false;

    // UI/Map
    public static Color Background_Color { get; set; } = Color.Black;
    public static Color line_indicator_color = Color.Gray;
    public const int line_indicator_thickness = 5;

    // Debugging
    public const bool limit_Debug_Message_Repeats = true;
    public const int max_Debug_Message_Repeats = 5;
    public const bool print_Essential_Debug_Only = false;

    // Controls
    //public const Keys camera_Move = Keys. // !!!

}
