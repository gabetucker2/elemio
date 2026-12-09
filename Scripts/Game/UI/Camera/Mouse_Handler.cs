using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

using static elemio.Camera_Handler;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Mouse_Handler {
    internal static int GetScrollWheelValue() =>
        Mouse.GetState().ScrollWheelValue;

    internal static bool IsButtonDown(MouseButton mouse_button) {

        MouseState mouse_state = Mouse.GetState();

        return mouse_button switch {
            MouseButton.Left => mouse_state.LeftButton == ButtonState.Pressed,
            MouseButton.Middle => mouse_state.MiddleButton == ButtonState.Pressed,
            MouseButton.Right => mouse_state.RightButton == ButtonState.Pressed,
            MouseButton.XButton1 => mouse_state.XButton1 == ButtonState.Pressed,
            MouseButton.XButton2 => mouse_state.XButton2 == ButtonState.Pressed,
            _ => false
        };
    }

    internal static Vector2 GetPosition() {

        MouseState mouse_state = Mouse.GetState();
        return new(mouse_state.X, mouse_state.Y);
    }

    internal static Coords2 GetPosition(CoordSpace coord_space) {

        Vector2 screen_position = GetPosition();
        Coords2 camera_position = new(
            screen_position.X - Main_Camera.Camera_Rect.Width / 2f,
            Main_Camera.Camera_Rect.Height / 2f - screen_position.Y,
            CoordSpace.CameraSpace
        );

        return camera_position.NewWithCoordSpace(coord_space);
    }
}
