using System;
using Microsoft.Xna.Framework;
using static elemio.Camera_Handler;

namespace elemio;

internal static partial class Coord_Structs {
    private static float Get_Camera_Global_Center_Component(
        CoordDimension coord_dimension) {

        return coord_dimension switch {
            CoordDimension.X => Main_Camera.Global_Center_V2.X,
            CoordDimension.Y => Main_Camera.Global_Center_V2.Y,
            _ => throw new ArgumentOutOfRangeException(nameof(coord_dimension))
        };
    }

    private static float Camera_To_Global(
        float camera_value,
        CoordDimension coord_dimension) {

        float camera_global_center = Get_Camera_Global_Center_Component(coord_dimension);
        return camera_value + camera_global_center;
    }

    private static float Global_To_Camera(
        float global_value,
        CoordDimension coord_dimension) {

        float camera_global_center = Get_Camera_Global_Center_Component(coord_dimension);
        return global_value - camera_global_center;
    }

    internal static Vector2 To_Screen_Vector2(this Coords2 coords) {
        Vector2 camera_coords = coords
            .To_Space_As_New(CoordSpace.CameraSpace)
            .V2;

        return new(
            camera_coords.X + Main_Camera.Camera_Rect.Width / 2f,
            Main_Camera.Camera_Rect.Height / 2f - camera_coords.Y
        );
    }
}
