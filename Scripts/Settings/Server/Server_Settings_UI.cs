using Microsoft.Xna.Framework;

using static elemio.Direction_Struct;
using static elemio.Team_Structs;

namespace elemio;

internal static partial class Server_Settings {
    internal const float counter_mult_offset_per_t1 = 0.1f;

    internal const float line_default_alpha_perpendicular = 0.5f; // Default perp line alpha to midpoint
    internal const float line_default_alpha_anchor = 0.5f;
    internal static Vector2 Default_Direction_V2 = new(0, 1); // Up one unit interval
    internal static Direction2 Default_Direction = new();

    internal const float gridline_point_spacing = 40f;
    internal const float building_variance_radius = 0.2f;

    internal const float resource_radius = 0.3f;
}
