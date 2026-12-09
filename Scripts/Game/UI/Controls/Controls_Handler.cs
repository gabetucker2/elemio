using System;
using System.Collections.Generic;

namespace elemio;

internal static class Controls_Handler {
    private static readonly HashSet<MouseButton> _Buttons_Down = [];
    private static readonly HashSet<MouseButton> _Completed_Clicks = [];

    internal static void Update() {
        _Completed_Clicks.Clear();

        foreach (MouseButton mouse_button in Enum.GetValues<MouseButton>()) {
            bool was_down = _Buttons_Down.Contains(mouse_button);
            bool is_down = Mouse_Handler.IsButtonDown(mouse_button);

            if (was_down && !is_down)
                _Completed_Clicks.Add(mouse_button);

            if (is_down)
                _Buttons_Down.Add(mouse_button);
            else
                _Buttons_Down.Remove(mouse_button);
        }
    }

    internal static bool ClickCompleted(MouseButton mouse_button) =>
        _Completed_Clicks.Contains(mouse_button);

    internal static void Reset() {
        _Buttons_Down.Clear();
        _Completed_Clicks.Clear();
    }
}
