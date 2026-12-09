using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Coord_Structs;
using static elemio.Float_Functions_Extension;
using static elemio.Icon_Structs;

namespace elemio;

// !!! review
internal static class Icon_Draw {

    internal static void Update(float elapsed_seconds) {
        Coords2 mouse_position = Mouse_Handler.GetPosition(CoordSpace.GlobalSpace);

        foreach (Building building in Building_Handler.Buildings) {
            building.SetIconFocused(Map_Focus.IsFocused(building));
            building.SetIconHovered(
                Map_Focus.IsHovered(building, mouse_position)
            );

            bool is_focus_animation_active =
                building.Icon_Is_Focused || building.Icon_Is_Hovered;
            bool is_peripheral_animation_active =
                building.Icon_Is_Hovered && !building.Icon_Is_Focused;

            if (is_focus_animation_active)
                building.Icon_Focus_Animation.WindUp();
            else
                building.Icon_Focus_Animation.WindDown();

            if (is_peripheral_animation_active)
                building.Peripheral_Offset_Animation.WindUp();
            else
                building.Peripheral_Offset_Animation.WindDown();

            building.Icon_Focus_Animation.Update(elapsed_seconds);
            building.Peripheral_Offset_Animation.Update(elapsed_seconds);

            if (is_peripheral_animation_active)
                building.UpdatePeripheralAnimations(elapsed_seconds);
        }
    }

    internal static void Draw() {
        foreach (Building building in Building_Handler.Buildings)
            Draw(
                building.Icon,
                building.GetAnimationPosition(),
                building.Icon_Focus_Animation.Alpha
            );
    }

    internal static void Draw(
        Icon icon,
        Coords2 animation_position,
        float focus_alpha) {

        ArgumentNullException.ThrowIfNull(icon.Icon_Data.Texture);
        ArgumentOutOfRangeException.ThrowIfLessThan(focus_alpha, 0f);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(focus_alpha, 1f);

        Texture2D texture = icon.Icon_Data.Texture;
        float camera_scale = Texture_Downscale_Handler.GetCameraScale(
            CoordSpace.GlobalSpace
        );
        float texture_scale = Server_Settings.gridline_point_spacing
            * camera_scale
            * Client_Settings.icon_default_scale_factor
            / Math.Max(texture.Width, texture.Height);

        texture_scale *= Lerp(
            focus_alpha,
            1f,
            Client_Settings.icon_focus_upscale_factor
        );

        Vector3 color_dull = icon.Team.Color_Dull.ToVector3();
        Vector3 color_bright = icon.Team.Color_Bright.ToVector3();
        Color color = new(
            Lerp(focus_alpha, color_dull.X, color_bright.X),
            Lerp(focus_alpha, color_dull.Y, color_bright.Y),
            Lerp(focus_alpha, color_dull.Z, color_bright.Z)
        );

        Vector2 position = animation_position.ToScreenVector2();
        Vector2 resource_offset_screen = new(
            icon.Icon_Data.Resource_Offset.X * camera_scale,
            -icon.Icon_Data.Resource_Offset.Y * camera_scale
        );

        Shape_Handler.Sprite_Batch.Draw(
            texture,
            position + resource_offset_screen,
            sourceRectangle: null,
            color: color,
            rotation: 0f,
            origin: new Vector2(texture.Width / 2f, texture.Height / 2f),
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }

}
