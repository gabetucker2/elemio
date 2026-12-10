using Microsoft.Xna.Framework;

namespace elemio;

internal static class Scene_Structs {
    internal readonly struct Scene(
        string name,
        Color color_background,
        Color color_neutral_dull,
        Color color_neutral_vibrant,
        Color color_agnostic_dull,
        Color color_agnostic_vibrant) {

        internal readonly string Name = name;
        internal readonly Color Color_Background = color_background;
        internal readonly Color Color_Neutral_Dull = color_neutral_dull;
        internal readonly Color Color_Neutral_Vibrant =
            color_neutral_vibrant;
        internal readonly Color Color_Agnostic_Dull = color_agnostic_dull;
        internal readonly Color Color_Agnostic_Vibrant =
            color_agnostic_vibrant;
    }
}
