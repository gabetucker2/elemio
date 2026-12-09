using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Coord_Structs;
using static elemio.Icon_Structs;

namespace elemio;

// !!! review
internal static class Icon_Draw {

    internal static void Draw() {
        foreach (Building building in Building_Handler.Buildings)
            Draw(building.Icon, building.Tile);
    }

    internal static void Draw(Icon icon, CoordsTile tile) {
        ArgumentNullException.ThrowIfNull(icon.Texture);

        Texture2D texture = icon.Texture;
        float camera_scale = Texture_Downscale_Handler.GetCameraScale(
            CoordSpace.GlobalSpace
        );
        float texture_scale = Server_Settings.gridline_point_spacing
            * camera_scale
            * 0.3f // !!! outsource later?
            / Math.Max(texture.Width, texture.Height);

        Vector2 position = tile.Coords2.ToScreenVector2();
        Vector2 resource_offset_screen = new(
            icon.Resource_Offset.X * camera_scale,
            -icon.Resource_Offset.Y * camera_scale
        );

        Shape_Handler.Sprite_Batch.Draw(
            texture,
            position + resource_offset_screen,
            sourceRectangle: null,
            color: icon.Color,
            rotation: 0f,
            origin: new Vector2(texture.Width / 2f, texture.Height / 2f),
            scale: texture_scale,
            effects: SpriteEffects.None,
            layerDepth: 0f
        );
    }

}
