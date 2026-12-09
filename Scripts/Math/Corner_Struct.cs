using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;

namespace elemio;

internal static partial class Corner_Struct {
    internal readonly struct Corner {
        internal readonly Coords2 Position;
        internal readonly Direction2 Direction;

        internal Corner(Coords2 position, Direction2 direction) {
            Position = position;
            Direction = direction;
        }

        internal Corner(
            Coords2 origin,
            Vector2 local_offset,
            Direction2 object_direction) {

            Vector2 rotated_offset = local_offset.RotateByD2(
                Vector2.Zero,
                object_direction
            );

            Position = origin.Plus(rotated_offset);
            Direction = rotated_offset == Vector2.Zero
                ? object_direction
                : new Direction2(rotated_offset);
        }
    }
}
