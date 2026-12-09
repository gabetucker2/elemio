using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Coord_Structs;
using static elemio.Icon_Structs;

namespace elemio;

// !!! review
internal static class Icon_Draw {

    internal static void Draw() {
        Coords2 mouse_position = Mouse_Handler.GetPosition(CoordSpace.GlobalSpace);

        foreach (Building building in Building_Handler.Buildings)
            Draw(building.Icon, building.Tile, mouse_position);
    }

    internal static void Draw(Icon icon, CoordsTile tile) =>
        Draw(
            icon,
            tile,
            Mouse_Handler.GetPosition(CoordSpace.GlobalSpace)
        );

    private static void Draw(
        Icon icon,
        CoordsTile tile,
        Coords2 mouse_position) {

        ArgumentNullException.ThrowIfNull(icon.Icon_Data.Texture);

        Texture2D texture = icon.Icon_Data.Texture;
        float mouse_hover_radius_squared =
            Client_Settings.mouse_hover_radius
            * Client_Settings.mouse_hover_radius;
        bool is_hovered = Vector2.DistanceSquared(
            tile.Coords2.V2,
            mouse_position.V2
        ) <= mouse_hover_radius_squared;

        float camera_scale = Texture_Downscale_Handler.GetCameraScale(
            CoordSpace.GlobalSpace
        );
        float texture_scale = Server_Settings.gridline_point_spacing
            * camera_scale
            * 0.3f // !!! outsource later?
            / Math.Max(texture.Width, texture.Height);

        if (is_hovered)
            texture_scale *= Client_Settings.icon_focus_upscale_factor;

        Vector2 position = tile.Coords2.ToScreenVector2();
        Vector2 resource_offset_screen = new(
            icon.Icon_Data.Resource_Offset.X * camera_scale,
            -icon.Icon_Data.Resource_Offset.Y * camera_scale
        );

        Shape_Handler.Sprite_Batch.Draw(
            texture,
            position + resource_offset_screen,
            sourceRectangle: null,
            color:
                is_hovered
                    ? icon.Team.Color_Bright
                    : icon.Team.Color_Dull,
            rotation: 0f,
            origin: new Vector2(texture.Width / 2f, texture.Height / 2f),
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }

}
