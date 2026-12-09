using Microsoft.Xna.Framework;

using static elemio.Icon_Structs;

namespace elemio;

internal static class IconPack_Initializer {

    // Manually add below ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    internal static void Initialize() {
        IconPack[] icon_packs = [
            new IconPack(
                "Adobe",
                "Images/Icons/Packs/Adobe",
                Vector2.Zero,
                Vector2.Zero,
                Vector2.Zero
            )
        ];

        IconPack_Handler.Initialize(icon_packs);
    }

    internal static void Uninitialize() =>
        IconPack_Handler.Uninitialize();
}
