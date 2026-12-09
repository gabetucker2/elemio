using System;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Route_Struct {
    internal readonly struct Route {
        internal Building Building_A { get; }
        internal Building Building_B { get; }
        internal Vector2Line Line { get; }
        internal LineConfiguration Line_Configuration { get; }

        internal Route(
            Building building_a,
            Building building_b,
            LineConfiguration line_configuration) {

            ArgumentNullException.ThrowIfNull(building_a);
            ArgumentNullException.ThrowIfNull(building_b);

            if (ReferenceEquals(building_a, building_b))
                throw new ArgumentException(
                    "A route requires two different buildings."
                );

            Building_A = building_a;
            Building_B = building_b;
            Line_Configuration = line_configuration;
            Line = GetBufferedLine(
                building_a,
                building_b,
                line_configuration.Buffer_Shrink
            );
        }

        private static Vector2Line GetBufferedLine(
            Building building_a,
            Building building_b,
            float buffer_shrink) {

            Vector2Line full_line = new(
                building_a.Tile.Coords2,
                building_b.Tile.Coords2
            );

            if (full_line.Length == 0f)
                return full_line;

            Vector2 direction = full_line.Delta_Unit;
            float a_radius = building_a.GetProjectedRadius(direction);
            float b_radius = building_b.GetProjectedRadius(direction);
            float margin = Math.Max(0f, buffer_shrink);
            float inset_a = a_radius + margin;
            float inset_b = b_radius + margin;

            if (inset_a + inset_b >= full_line.Length)
                return new Vector2Line(full_line.Center, full_line.Center);

            Coords2 a = full_line.A.Plus(direction * inset_a);
            Coords2 b = full_line.B.Minus(direction * inset_b);
            return new Vector2Line(a, b);
        }
    }
}
