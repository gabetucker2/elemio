namespace elemio;

internal static partial class Client_Settings {

    internal const string Client_Scene_Name = "Plains";

    internal const float line_indicator_thickness = 1f;
    internal const float plus_lines_lengths = 8f;
    internal const float mouse_gridline_render_radius = 150f;
    internal const float mouse_hover_building_radius = 4f;
    internal const float mouse_hover_caravan_radius = 2f;

    internal const float icon_default_scale_factor = 0.2f;

    internal const AnimationType icon_focus_animation_type = AnimationType.Tanh;
    internal const float icon_focus_upscale_factor = 1.05f;
    internal const float icon_focus_wind_up_time_seconds = 0.15f;
    internal const float icon_focus_wind_down_time_seconds = 0.1f;

    internal const AnimationType icon_float_animation_type = AnimationType.Lerp;
    internal const float building_float_radius = 0.0075f;
    internal const float building_float_speed = 0.2f;
    internal const float caravan_float_radius = 0.005f;
    internal const float caravan_float_speed = 0.15f;
    internal const float float_animation_speed_factor = 1.5f;

    internal const LineType route_line_type = LineType.Dashed;
    internal const float route_line_dash_thickness = 0.5f;
    internal const float route_line_trim_buffer = 2f; // trim the length on either side so it doesn't overlap with other icons
    internal const float route_line_dash_length = 0.25f;
    internal const float route_line_dash_spacing = 1.3f;
}
