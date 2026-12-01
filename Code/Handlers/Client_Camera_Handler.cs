using System;
using Microsoft.Xna.Framework;

namespace elemio;

public static class Client_Camera_Handler
{
    private static GameWindow _window;
    public static Vector2 camera_center = Map_Client_Data.map_client_origin;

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

    public static Vector2 Get_Coords(this Vector2 _pos, Coord_Type coord_type)
    {
        ArgumentNullException.ThrowIfNull(_window, "Client_Camera_Handler.Initialize must run before Get_Coords.");

        Vector2 render_offset = coord_type switch
        {
            // e.g. so UI will follow camera
            Coord_Type.Respect_To_Camera => new Vector2(
                window_right_border_x,
                window_bottom_border_y
            ),
            // Offset with cam position so it doesn't follow camera
            Coord_Type.Respect_To_Global => new Vector2(
                window_right_border_x,
                window_bottom_border_y
            ) + camera_center,
            _ => throw new ArgumentOutOfRangeException(
                nameof(coord_type),
                coord_type,
                "Unsupported coordinate type."
            ),
        };

        return _pos + render_offset;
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
