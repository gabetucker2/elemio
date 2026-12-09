using System;

namespace elemio;

internal static class Texture_Downscale_Handler {

    private const float Source_Pixels_Per_Camera_Pixel = 4f;
    private const int Minimum_Source_Texture_Diameter = 8;
    private const int Maximum_Source_Texture_Diameter = 1024;

    internal static float GetCameraScale(CoordSpace coord_space) =>
        coord_space switch {
            CoordSpace.CameraSpace => 1f,
            CoordSpace.GlobalSpace => 1f / Camera_Handler.Main_Camera.Distance,
            _ => throw new ArgumentOutOfRangeException(nameof(coord_space))
        };

    internal static float GetCameraPixelRadius(
        float radius,
        CoordSpace coord_space) {

        ArgumentOutOfRangeException.ThrowIfLessThan(radius, 0f);
        return radius * GetCameraScale(coord_space);
    }

    internal static int GetSourceTextureDiameter(float camera_pixel_radius) {
        ArgumentOutOfRangeException.ThrowIfLessThan(camera_pixel_radius, 0f);

        float camera_pixel_diameter = camera_pixel_radius * 2f;
        float target_source_diameter = camera_pixel_diameter * Source_Pixels_Per_Camera_Pixel;
        int source_texture_diameter = Minimum_Source_Texture_Diameter;

        while (
            source_texture_diameter < target_source_diameter
            && source_texture_diameter < Maximum_Source_Texture_Diameter
        ) {
            source_texture_diameter *= 2;
        }

        return source_texture_diameter;
    }

    internal static float GetTextureScale(
        float camera_pixel_radius,
        int source_texture_diameter) {

        ArgumentOutOfRangeException.ThrowIfLessThan(camera_pixel_radius, 0f);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(source_texture_diameter, 0);

        return camera_pixel_radius * 2f / source_texture_diameter;
    }
}
