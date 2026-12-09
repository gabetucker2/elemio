using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Icon_Structs;

namespace elemio;

internal readonly struct AnimationIconDefinition(
    IconData icon_data,
    Vector2 offset_ratio,
    AnimationType animation_type,
    Rotation rotation,
    float rotations_per_second) {

    internal readonly IconData Icon_Data = icon_data;
    internal readonly Vector2 Offset_Ratio = offset_ratio;
    internal readonly AnimationType Animation_Type = animation_type;
    internal readonly Rotation Rotation = rotation;
    internal readonly float Rotations_Per_Second = rotations_per_second;
}

internal sealed class AnimationIcon : ShapeObject {
    internal Icon Icon { get; }
    internal Vector2 Offset_Ratio { get; }
    internal Vector2 Offset { get; }
    internal AnimationType Animation_Type { get; }
    internal Rotation Rotation { get; }
    internal float Rotations_Per_Second { get; }
    internal Animation_Rotate Rotate_Animation { get; }

    internal float Rotation_Rads => Rotate_Animation?.Rads ?? 0f;

    internal AnimationIcon(
        Icon icon,
        Vector2 offset_ratio,
        Vector2 offset,
        AnimationType animation_type,
        Rotation rotation,
        float rotations_per_second,
        Coords2 center,
        Direction2 direction)
        : base(center, direction) {

        Icon = icon;
        Offset_Ratio = offset_ratio;
        Offset = offset;
        Animation_Type = animation_type;
        Rotation = rotation;
        Rotations_Per_Second = rotations_per_second;
        Rotate_Animation = animation_type == AnimationType.Rotate
            ? new Animation_Rotate(
                rotations_per_second,
                rotation
            )
            : null;
    }

    internal void Update(float elapsed_seconds) =>
        Rotate_Animation?.Update(elapsed_seconds);
}
