using Microsoft.Xna.Framework;

namespace elemio;

internal static class Mouse_Pan_Camera {

    private static Vector2? _Previous_Mouse_Position;

    // write manually with func !!!

    internal static void Update() {

        if (!Mouse_Handler.IsButtonDown(Client_Settings.camera_pan_mouse)) {
            _Previous_Mouse_Position = null;
            return;
        }

        Vector2 mouse_position = Mouse_Handler.GetPosition();

        if (_Previous_Mouse_Position is null) {
            _Previous_Mouse_Position = mouse_position;
            return;
        }

        Vector2 mouse_offset = mouse_position - _Previous_Mouse_Position.Value;
        Vector2 camera_center = Camera_Handler.Main_Camera.Global_Center_V2;
        float camera_distance = Camera_Handler.Main_Camera.Distance;

        Camera_Handler.SetCameraGlobalCenter(
            camera_center.X - mouse_offset.X * camera_distance,
            camera_center.Y + mouse_offset.Y * camera_distance
        );

        _Previous_Mouse_Position = mouse_position;
    }
}
