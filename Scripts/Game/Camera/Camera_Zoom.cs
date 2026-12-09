using System;
using Microsoft.Xna.Framework;

namespace elemio;

internal static class Camera_Zoom {

    private static int? _Previous_Scroll_Wheel_Value;

    internal static void Update() {

        int scroll_wheel_value = Mouse_Handler.GetScrollWheelValue();

        if (_Previous_Scroll_Wheel_Value is null) {
            _Previous_Scroll_Wheel_Value = scroll_wheel_value;
            return;
        }

        int scroll_offset = scroll_wheel_value - _Previous_Scroll_Wheel_Value.Value;
        _Previous_Scroll_Wheel_Value = scroll_wheel_value;

        if (scroll_offset > 0)
            Apply(MouseScrollDirection.Up);
        else if (scroll_offset < 0)
            Apply(MouseScrollDirection.Down);
    }

    private static void Apply(MouseScrollDirection scroll_direction) {

        float camera_distance = Camera_Handler.Main_Camera.Distance;
        float camera_distance_new;

        if (scroll_direction == Client_Settings.camera_zoom_in)
            camera_distance_new = camera_distance / Client_Settings.camera_zoom_factor;
        else if (scroll_direction == Client_Settings.camera_zoom_out)
            camera_distance_new = camera_distance * Client_Settings.camera_zoom_factor;
        else
            return;

        camera_distance_new = Math.Clamp(
            camera_distance_new,
            Client_Settings.camera_distance_closest,
            Client_Settings.camera_distance_furthest
        );

        if (camera_distance_new == camera_distance)
            return;

        Camera_Handler.Camera camera = Camera_Handler.Main_Camera;
        Vector2 camera_center = camera.Global_Center_V2;
        Vector2 cursor_global = Mouse_Handler
            .GetPosition(CoordSpace.GlobalSpace)
            .V2;

        cursor_global = new(
            Math.Clamp(
                cursor_global.X,
                camera_center.X - camera.Global_Rect.Width_Half,
                camera_center.X + camera.Global_Rect.Width_Half
            ),
            Math.Clamp(
                cursor_global.Y,
                camera_center.Y - camera.Global_Rect.Height_Half,
                camera_center.Y + camera.Global_Rect.Height_Half
            )
        );

        float distance_ratio = camera_distance_new / camera_distance;
        Vector2 camera_center_new = cursor_global.Lerp(
            distance_ratio,
            camera_center
        );

        Camera_Handler.SetCameraDistance(camera_distance_new);
        Camera_Handler.SetCameraGlobalCenter(camera_center_new);
    }
}
