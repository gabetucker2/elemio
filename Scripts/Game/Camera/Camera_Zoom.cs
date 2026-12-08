namespace elemio;

internal static class Camera_Zoom {

    private const float Zoom_Factor = 1.1f;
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

        if (scroll_direction == Client_Settings.camera_zoom_in)
            Camera_Handler.SetCameraDistance(camera_distance / Zoom_Factor);
        else if (scroll_direction == Client_Settings.camera_zoom_out)
            Camera_Handler.SetCameraDistance(camera_distance * Zoom_Factor);
    }
}
