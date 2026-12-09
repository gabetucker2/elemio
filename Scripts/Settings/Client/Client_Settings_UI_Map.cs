using Microsoft.Xna.Framework;

namespace elemio;

internal static partial class Client_Settings {
    internal static Color Color_Background = new(0.01f, 0f, 0.075f);
    internal static Color Color_Line_Indicator = new(0.075f, 0.075f, 0.15f);

    // Gridlines
    internal const float line_indicator_thickness = 1f;
    internal const float plus_lines_lengths = 8f;
    internal const bool rounded_gridlines = true;
    internal const float mouse_gridline_render_radius = 150f;
    internal const float mouse_hover_radius = 12.5f;
    internal const float icon_focus_upscale_factor = 1.5f;
}
