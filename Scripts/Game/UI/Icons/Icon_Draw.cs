using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Coord_Structs;
using static elemio.Float_Functions_Extension;
using static elemio.Icon_Structs;

namespace elemio;

internal static class Icon_Draw {
    internal static void Update(float elapsed_seconds) {
        foreach (Building building in Building_Handler.Buildings)
            Update(building, elapsed_seconds);

        foreach (Caravan caravan in Caravan_Handler.Caravans)
            Update(caravan, elapsed_seconds);
    }

    internal static void Draw() {
        foreach (Building building in Building_Handler.Buildings)
            Draw(building);

        foreach (Caravan caravan in Caravan_Handler.Caravans)
            Draw(caravan);
    }

    private static void Update(
        IconObject icon_object,
        float elapsed_seconds) {

        icon_object.SetIconFocused(Map_Focus.IsFocused(icon_object));
        icon_object.SetIconHovered(Map_Focus.IsHovered(icon_object));
        icon_object.Update(elapsed_seconds);
    }

    private static void Draw(IconObject icon_object) {
        float focus_alpha = icon_object.Icon_Focus_Animation.Alpha;
        float texture_scale = GetTextureScale(icon_object);

        DrawTexture(
            icon_object.Icon,
            icon_object.GetAnimationPosition(),
            texture_scale,
            icon_object.GetSpriteRotationRads(),
            focus_alpha
        );

        foreach (AnimationIcon animation_icon in icon_object.Animation_Icons) {
            DrawTexture(
                animation_icon.Icon,
                animation_icon.Center,
                texture_scale,
                icon_object.GetSpriteRotationRads()
                    + animation_icon.Rotation_Rads,
                focus_alpha
            );
        }
    }

    private static float GetTextureScale(IconObject icon_object) {
        Texture2D texture = icon_object.Icon.Icon_Data.Texture;
        float camera_scale = Texture_Downscale_Handler.GetCameraScale(
            CoordSpace.GlobalSpace
        );

        return Server_Settings.gridline_point_spacing
            * camera_scale
            * Client_Settings.icon_default_scale_factor
            / Math.Max(texture.Width, texture.Height)
            * icon_object.GetFocusScale();
    }

    private static void DrawTexture(
        Icon icon,
        Coords2 position,
        float texture_scale,
        float global_rotation,
        float focus_alpha) {

        ArgumentNullException.ThrowIfNull(icon.Icon_Data.Texture);
        ArgumentOutOfRangeException.ThrowIfLessThan(focus_alpha, 0f);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(focus_alpha, 1f);

        Texture2D texture = icon.Icon_Data.Texture;
        Vector3 color_dull = icon.Team.Color_Dull.ToVector3();
        Vector3 color_bright = icon.Team.Color_Bright.ToVector3();
        Color color = new(
            Lerp(focus_alpha, color_dull.X, color_bright.X),
            Lerp(focus_alpha, color_dull.Y, color_bright.Y),
            Lerp(focus_alpha, color_dull.Z, color_bright.Z)
        );

        ShapeObject_Handler.Sprite_Batch.Draw(
            texture,
            position.ToScreenVector2(),
            sourceRectangle: null,
            color: color,
            rotation: -global_rotation,
            origin: new Vector2(texture.Width / 2f, texture.Height / 2f),
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }
}
