using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

internal static partial class Icon_Structs {
    internal readonly struct IconData(
        Texture2D __Texture,
        Vector2 __Resource_Offset) {

        internal readonly Texture2D Texture = __Texture;
        internal readonly Vector2 Resource_Offset = __Resource_Offset;
    }
}
