using Microsoft.Xna.Framework;

using static elemio.Scene_Structs;
using static elemio.Scene_Handler;

namespace elemio;

internal static class Scene_Initializer {
    internal static void Initialize() {

        Scene_Handler.Initialize([
            new(
                "Nautical",
                new Color(0.01f, 0f, 0.075f),
                new Color(0.075f, 0.075f, 0.15f),
                new Color(0.15f, 0.15f, 0.3f),
                new Color(0.1f, 0.1f, 0.2f),
                new Color(0.2f, 0.2f, 0.4f)
            ),
            new(
                "Plains",
                new Color(0.12f, 0.49f, 0.25f),
                new Color(0.7f, 0.9f, 0.8f),
                new Color(0.8f, 1f, 0.9f),
                new Color(0.7f, 0.9f, 0.8f),
                new Color(0.8f, 1f, 0.9f)
            )
        ]);
    }
}
