using System;

using static elemio.Camera_Handler;

namespace elemio;

internal static class CoordSpace_Handler {
    private static float GetCameraGlobalCenterComponent(
        CoordDimension coord_dimension) =>
        coord_dimension switch {
            CoordDimension.X => Main_Camera.Global_Center_V2.X,
            CoordDimension.Y => Main_Camera.Global_Center_V2.Y,
            _ => throw new ArgumentOutOfRangeException(nameof(coord_dimension))
        };

    internal static float CameraToGlobal(
        float camera_value,
        CoordDimension coord_dimension) {

        float camera_global_center = GetCameraGlobalCenterComponent(coord_dimension);
        return camera_value * Main_Camera.Distance + camera_global_center;
    }

    internal static float GlobalToCamera(
        float global_value,
        CoordDimension coord_dimension) {

        float camera_global_center = GetCameraGlobalCenterComponent(coord_dimension);
        return (global_value - camera_global_center) / Main_Camera.Distance;
    }
}
