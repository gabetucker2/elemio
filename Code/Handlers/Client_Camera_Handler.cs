using System;
using Microsoft.Xna.Framework;

namespace elemio;

public static class Client_Camera_Handler
{
    private static GameWindow _window;

    // !!! Need better standard for naming coordinate types
    public static float window_left_border_x;
    public static float window_right_border_x;
    public static float window_top_border_y;
    public static float window_bottom_border_y;

    public static void Initialize(GameWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        _window = window;
        _window.ClientSizeChanged += On_Client_Size_Changed;

        Update();
        Map_Client.Update();
    }

    private static void On_Client_Size_Changed(object sender, EventArgs event_args)
    {
        Update();
    }

    public static Vector2 Coords_To_Cam(this Vector2 _pos)
    {
        if (_window is null)
            throw new InvalidOperationException("Client_Camera_Handler.Initialize must run before Coords_To_Cam.");

        return new Vector2(
            _pos.X + window_right_border_x,
            _pos.Y + window_bottom_border_y
        );
    }

    public static void Update()
    {
        if (_window is null)
            throw new InvalidOperationException("Client_Camera_Handler.Initialize must run before Update.");

        Rectangle client_bounds = _window.ClientBounds;
        float half_window_width = client_bounds.Width / 2f;
        float half_window_height = client_bounds.Height / 2f;

        window_left_border_x = -half_window_width;
        window_right_border_x = half_window_width;
        window_top_border_y = -half_window_height;
        window_bottom_border_y = half_window_height;
    }

    public static void Dispose()
    {
        if (_window is not null)
            _window.ClientSizeChanged -= On_Client_Size_Changed;

        _window = null;
    }
}
