namespace elemio;

internal static partial class Client_Settings {

    // Mouse
    //   UI
    internal const MouseButton focus = MouseButton.Left;
    internal const MouseButton camera_pan_mouse = MouseButton.Middle;
    internal const MouseScrollDirection camera_zoom_in = MouseScrollDirection.Up;
    internal const MouseScrollDirection camera_zoom_out = MouseScrollDirection.Down;
    internal const float
        camera_zoom_factor = 1.15f, // Must stay in range of (1, N), and 1.25 is fast
        camera_distance_default = 0.1f,
        camera_distance_closest = 0.01f,
        camera_distance_furthest = 1f;
}
