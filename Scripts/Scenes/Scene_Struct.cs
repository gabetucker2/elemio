using Microsoft.Xna.Framework;

namespace elemio;

internal static class Scene_Structs {
    internal readonly struct Scene(
        string name,
        Color color_background,
        Color color_neutral_dull,
        Color color_neutral_vibrant) {

        internal readonly string Name = name;
        internal readonly Color Color_Background = color_background;
        internal readonly Color Color_Neutral_Dull = color_neutral_dull;
        internal readonly Color Color_Neutral_Vibrant =
            color_neutral_vibrant;
    }
}
