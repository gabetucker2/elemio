using System;

namespace elemio;

internal sealed class Animation_Rotate {
    private const float Full_Turn = MathF.PI * 2f;

    private readonly float _Rotations_Per_Second;
    private readonly Rotation _Rotation;

    internal float Rads { get; private set; }

    internal Animation_Rotate(
        float rotations_per_second,
        Rotation rotation) {

        if (!float.IsFinite(rotations_per_second))
            throw new ArgumentOutOfRangeException(nameof(rotations_per_second));

        _Rotations_Per_Second = rotations_per_second;
        _Rotation = rotation;
    }

    internal void Update(float elapsed_seconds) {
        if (!float.IsFinite(elapsed_seconds) || elapsed_seconds < 0f)
            throw new ArgumentOutOfRangeException(nameof(elapsed_seconds));

        float direction = _Rotation switch {
            Rotation.Clockwise => -1f,
            Rotation.CounterClockwise => 1f,
            _ => throw new ArgumentOutOfRangeException(nameof(_Rotation))
        };

        Rads = (
            Rads
            + direction * elapsed_seconds * _Rotations_Per_Second * Full_Turn
        ).WrapRads();
    }
}
