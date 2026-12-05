using Microsoft.Xna.Framework;
using System;

namespace elemio;

internal static class Camera_Handler {

    private static Camera _Main_Camera;
    internal static Camera Main_Camera {
        get => _Main_Camera;
        private set => _Main_Camera = value;
    }

    internal struct Camera {

        private readonly GameWindow Game_Window;

        // Canonical camera state. Rectangles are derived views of these vectors.
        internal Vector2 Global_Center_V2 { get; private set; }
        private Vector2 Viewport_Size { get; set; }

        internal Shape_Structs.Rectangle Camera_Rect { get; private set; }
        internal Shape_Structs.Rectangle Global_Rect { get; private set; }

        public Camera(GameWindow __Game_Window) {

            ArgumentNullException.ThrowIfNull(__Game_Window);

            Game_Window = __Game_Window;
            Global_Center_V2 = Vector2.Zero;
            Viewport_Size = new(
                Game_Window.ClientBounds.Width,
                Game_Window.ClientBounds.Height
            );

            // Initialize states
            Camera_Rect = default;
            Global_Rect = default;
        }

        internal void UpdateRects() {

            Viewport_Size = new(
                Game_Window.ClientBounds.Width,
                Game_Window.ClientBounds.Height
            );

            Camera_Rect = new(
                Vector2.Zero,
                Viewport_Size.X,
                Viewport_Size.Y,
                CoordSpace.CameraSpace
            );

            Global_Rect = new(
                Global_Center_V2,
                Viewport_Size.X,
                Viewport_Size.Y,
                CoordSpace.GlobalSpace
            );
        }

        internal void SetGlobalCenter(Vector2 global_center) {
            Global_Center_V2 = global_center;
            UpdateRects();
        }

    }

    internal static void Initialize(this GameWindow game_window) {
        Main_Camera = new(game_window);
        game_window.ClientSizeChanged += UpdateCameraOnWindowSizeChange;

        _Main_Camera.UpdateRects();
    }

    internal static void Uninitialize(this GameWindow game_window) {
        game_window?.ClientSizeChanged -= UpdateCameraOnWindowSizeChange;
    }

    internal static void SetCameraGlobalCenter(Vector2 global_center) {
        _Main_Camera.SetGlobalCenter(global_center);
    }

    private static void UpdateCameraOnWindowSizeChange(object sender, EventArgs event_args) {
        _Main_Camera.UpdateRects();
    }
}
