using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using static elemio.Icon_Structs;

namespace elemio;

internal static class IconPack_Initializer {
    private const string Adobe_Folder = "Images/Icons/Packs/Adobe";

    internal const float
        Adobe_Caravan_Animate_1_Rotations_Per_Second = 0.125f;
    internal const float
        Adobe_Caravan_Animate_2_Rotations_Per_Second = 0.175f;

    // Manually add below ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    internal static void Initialize() {
        ValidateFolder(Adobe_Folder);

        IconData caravan_animate_1 = LoadIcon(
            Adobe_Folder,
            "Caravan_Animate_1"
        );
        IconData caravan_animate_2 = LoadIcon(
            Adobe_Folder,
            "Caravan_Animate_2"
        );

        AnimationIconDefinition[] caravan_animations = [
            new(
                caravan_animate_1,
                new Vector2(-0.287f, -0.49f),
                AnimationType.Rotate,
                Rotation.Clockwise,
                Adobe_Caravan_Animate_2_Rotations_Per_Second
            ),
            new(
                caravan_animate_2,
                new Vector2(0.253f, -0.45f),
                AnimationType.Rotate,
                Rotation.Clockwise,
                Adobe_Caravan_Animate_1_Rotations_Per_Second
            )
        ];

        IconPackData adobe_icon_pack = new(
            "Adobe",
            LoadIcon(Adobe_Folder, "Village"),
            LoadIcon(Adobe_Folder, "Checkpoint"),
            LoadIcon(Adobe_Folder, "City"),
            LoadIcon(Adobe_Folder, "Caravan", caravan_animations),
            caravan_animate_1,
            caravan_animate_2
        );

        IconPack_Handler.Initialize([adobe_icon_pack]);
    }

    internal static void Uninitialize() =>
        IconPack_Handler.Uninitialize();

    private static IconData LoadIcon(
        string folder,
        string texture_name,
        AnimationIconDefinition[] animation_icons = null) =>
        new(
            Content_Handler.Main_Content.Load<Texture2D>(
                $"{folder}/{texture_name}"
            ),
            Vector2.Zero,
            animation_icons
        );

    private static void ValidateFolder(string folder) {
        var content = Content_Handler.Main_Content;
        string folder_path = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                content.RootDirectory,
                folder
            )
        );

        if (!Directory.Exists(folder_path))
            throw new DirectoryNotFoundException(
                $"Icon pack folder does not exist: {folder_path}"
            );
    }
}
