using System;
using Microsoft.Xna.Framework;

using static elemio.Camera_Handler;
using static elemio.Debug_Functions;

namespace elemio;

internal static partial class Coord_Structs {
    internal static Coords2 Lerp(
        this Coords2 a,
        float alpha,
        Coords2 b) {

        ExceptionForIncongruentCoordSpace(a, b);
        return new(a.V2.Lerp(alpha, b.V2), a.Coord_Space);
    }

    internal static Coords2 NewWithCoordSpace(
        this Coords2 these_coords,
        CoordSpace new_coord_space) {

        if (these_coords.Coord_Space != new_coord_space) {
            CoordSpace converted_coord_space;
            Vector2 coords_new;

            switch (these_coords.Coord_Space) {
                case CoordSpace.CameraSpace:
                    converted_coord_space = CoordSpace.GlobalSpace;
                    coords_new = these_coords.Global_Space;
                    break;
                case CoordSpace.GlobalSpace:
                    converted_coord_space = CoordSpace.CameraSpace;
                    coords_new = these_coords.Camera_Space;
                    break;
                default:
                    throw new Exception();
            }

            return new(
                coords_new,
                converted_coord_space
            );
        }

        return these_coords;
    }

    internal static Vector2 ToScreenVector2(this Coords2 coords) {
        Vector2 camera_coords = coords
            .NewWithCoordSpace(CoordSpace.CameraSpace)
            .V2;

        return new(
            camera_coords.X + Main_Camera.Camera_Rect.Width / 2f,
            Main_Camera.Camera_Rect.Height / 2f - camera_coords.Y
        );
    }

    internal static Coords2 RotateRespectToAnchor(
        this Coords2 coords,
        Coords2 anchor,
        float theta) {

        Direction2 direction = theta.RadsToDegs

    }

    internal static Coords2 RotateRespectToAnchor(
        this Coords2 coords,
        Coords2 anchor,
        Direction2 theta) {



    }
}
