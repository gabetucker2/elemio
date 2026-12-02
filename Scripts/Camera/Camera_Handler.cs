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

        internal Camera(GameWindow _Game_Window) {

            ArgumentNullException.ThrowIfNull(_Game_Window);

            Game_Window = _Game_Window;
            Global_Center_V2 = Vector2.Zero;
            Viewport_Size = new(
                Game_Window.ClientBounds.Width,
                Game_Window.ClientBounds.Height
            );

            // Initialize states
            Camera_Rect = default;
            Global_Rect = default;
        }

        internal void Update_Rects() {

            Viewport_Size = new(
                Game_Window.ClientBounds.Width,
                Game_Window.ClientBounds.Height
            );

            Camera_Rect = new(
                Coord_Space_Enums.Camera_Space,
                Vector2.Zero,
                Viewport_Size.X,
                Viewport_Size.Y
            );

            Global_Rect = new(
                Coord_Space_Enums.Global_Space,
                Global_Center_V2,
                Viewport_Size.X,
                Viewport_Size.Y
            );
        }

        internal void Set_Global_Center(Vector2 _Global_Center) {
            Global_Center_V2 = _Global_Center;
            Update_Rects();
        }

    }

    internal static void Initialize(this GameWindow Game_Window) {
        Main_Camera = new(Game_Window);
        Game_Window.ClientSizeChanged += Update_Camera_On_Window_Size_Change;

        _Main_Camera.Update_Rects();
    }

    internal static void Uninitialize(this GameWindow Game_Window) {
        Game_Window?.ClientSizeChanged -= Update_Camera_On_Window_Size_Change;
    }

    internal static void Set_Camera_Global_Center(Vector2 _Global_Center) {
        _Main_Camera.Set_Global_Center(_Global_Center);
    }

    private static void Update_Camera_On_Window_Size_Change(object sender, EventArgs event_args) {
        _Main_Camera.Update_Rects();
    }
}
