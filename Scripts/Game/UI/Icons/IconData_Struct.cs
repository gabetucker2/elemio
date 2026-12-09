using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace elemio;

internal static partial class Icon_Structs {
    internal readonly struct IconData {
        internal readonly Texture2D Texture;
        internal readonly Vector2 Resource_Location_Ratio;
        internal readonly IReadOnlyList<AnimationIconDefinition>
            Animation_Icons;

        internal IconData(
            Texture2D texture,
            Vector2 resource_location_ratio,
            IReadOnlyList<AnimationIconDefinition> animation_icons = null) {

            Texture = texture;
            Resource_Location_Ratio = resource_location_ratio;
            Animation_Icons = animation_icons
                ?? Array.Empty<AnimationIconDefinition>();
        }
    }
}
