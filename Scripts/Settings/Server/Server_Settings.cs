using Microsoft.Xna.Framework;

namespace elemio;

internal static class Server_Settings {
    internal const float counter_mult_offset_per_t1 = 0.1f;
    internal const float plus_lines_lengths = 100f;

    internal const float alpha_perp_line_default = 0.5f; // Default perp line alpha to midpoint
    internal const float alpha_midpoint = 0.5f;
    internal static Vector2Line_Struct.Vector2Line Default_Direction_V2L = new(
        new Vector2(0,0),
        new Vector2(0,1) // Up one unit interval
    );
}
