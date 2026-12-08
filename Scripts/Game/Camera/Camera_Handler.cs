using Microsoft.Xna.Framework;
using System;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Camera_Handler {

    private static Camera _Main_Camera;
    private static bool _Main_Camera_Initialized;
    internal static Camera Main_Camera {
        get {
            if (!_Main_Camera_Initialized)
                throw new InvalidOperationException("Camera must be initialized before access");

            return _Main_Camera;
        }
    }

    internal sealed class Camera {

        private readonly GameWindow _Game_Window;

        private Vector2 _Global_Center_V2;
        internal Vector2 Global_Center_V2 => _Global_Center_V2;

        private float _Distance;
        internal float Distance => _Distance;

        private Vector2 _Viewport_Size;

        private Rectangle _Camera_Rect;
        internal Rectangle Camera_Rect => _Camera_Rect;

        private Rectangle _Global_Rect;
        internal Rectangle Global_Rect => _Global_Rect;

        internal Camera(GameWindow __Game_Window) {

            ArgumentNullException.ThrowIfNull(__Game_Window);

            _Game_Window = __Game_Window;
            _Global_Center_V2 = Vector2.Zero;
            _Distance = Client_Settings.camera_distance_default;
            _Viewport_Size = new(
                _Game_Window.ClientBounds.Width,
                _Game_Window.ClientBounds.Height
            );

            _Camera_Rect = new(
                0f,
                0f,
                _Viewport_Size.X,
                _Viewport_Size.Y,
                null,
                CoordSpace.CameraSpace
            );

            _Global_Rect = new(
                _Global_Center_V2.X,
                _Global_Center_V2.Y,
                _Viewport_Size.X * _Distance,
                _Viewport_Size.Y * _Distance,
                null,
                CoordSpace.GlobalSpace
            );
        }

        internal void UpdateRects() {

            _Viewport_Size = new(
                _Game_Window.ClientBounds.Width,
                _Game_Window.ClientBounds.Height
            );

            _Camera_Rect = new(
                0f,
                0f,
                _Viewport_Size.X,
                _Viewport_Size.Y,
                null,
                CoordSpace.CameraSpace
            );

            _Global_Rect = new(
                _Global_Center_V2.X,
                _Global_Center_V2.Y,
                _Viewport_Size.X * _Distance,
                _Viewport_Size.Y * _Distance,
                null,
                CoordSpace.GlobalSpace
            );
        }

        internal void SetGlobalCenter(Vector2 global_center) {
            _Global_Center_V2 = global_center;
            UpdateRects();
        }

        internal void SetDistance(float distance) {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(distance, 0f);

            _Distance = distance;
            UpdateRects();
        }

        internal bool UsesGameWindow(GameWindow game_window) =>
            ReferenceEquals(_Game_Window, game_window);

    }

    internal static void Initialize(GameWindow game_window) {
        ArgumentNullException.ThrowIfNull(game_window);

        if (_Main_Camera_Initialized)
            throw new InvalidOperationException("Camera cannot be initialized more than once.");

        _Main_Camera = new(game_window);
        _Main_Camera_Initialized = true;
        game_window.ClientSizeChanged += UpdateCameraOnWindowSizeChange;
    }

    internal static void Uninitialize(GameWindow game_window) {
        ArgumentNullException.ThrowIfNull(game_window);

        if (!_Main_Camera_Initialized)
            throw new InvalidOperationException("Camera cannot be uninitialized before initialization.");

        if (!_Main_Camera.UsesGameWindow(game_window))
            throw new InvalidOperationException("Camera must be uninitialized using its original GameWindow.");

        game_window.ClientSizeChanged -= UpdateCameraOnWindowSizeChange;
        _Main_Camera = null;
        _Main_Camera_Initialized = false;
    }

    internal static void SetCameraGlobalCenter(Vector2 global_center) {
        if (!_Main_Camera_Initialized)
            throw new InvalidOperationException("Camera must be initialized before changing its center.");

        _Main_Camera.SetGlobalCenter(global_center);
    }

    internal static void SetCameraGlobalCenter(float x_global_center, float y_global_center) =>
        SetCameraGlobalCenter(new Vector2(x_global_center, y_global_center));

    internal static void SetCameraDistance(float distance) {
        if (!_Main_Camera_Initialized)
            throw new InvalidOperationException("Camera must be initialized before changing its distance.");

        _Main_Camera.SetDistance(distance);
    }

    private static void UpdateCameraOnWindowSizeChange(object sender, EventArgs event_args) {
        if (!_Main_Camera_Initialized)
            throw new InvalidOperationException("Camera received a resize event before initialization.");

        _Main_Camera.UpdateRects();
    }
}
