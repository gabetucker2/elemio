using System;
using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;

namespace elemio;

// !!! review
internal interface IPeripheral_Animation {
    Vector2 Offset { get; }
    void Update(float elapsed_seconds);
    Coords2 ApplyTo(Coords2 central_position, float central_alpha);
}

internal sealed class Animation_Focus_Float : IPeripheral_Animation {

    private const float Minimum_Target_Angle_Offset = MathF.PI * 1.5f;
    private const float Full_Turn = MathF.PI * 2f;

    private readonly float _Radius;
    private readonly float _Movement_Speed;
    private readonly Random _Random;

    private Vector2 _Transition_Start;
    private Vector2 _Transition_End;
    private float _Target_Angle;
    private float _Transition_Time_Seconds;
    private float _Elapsed_Transition_Seconds;

    internal Vector2 Offset { get; private set; }

    Vector2 IPeripheral_Animation.Offset => Offset;

    void IPeripheral_Animation.Update(float elapsed_seconds) =>
        Update(elapsed_seconds);

    Coords2 IPeripheral_Animation.ApplyTo(
        Coords2 central_position,
        float central_alpha) =>
        ApplyTo(central_position, central_alpha);

    internal Animation_Focus_Float(
        float radius,
        float movement_speed,
        int random_seed) {

        if (!float.IsFinite(radius) || radius < 0f)
            throw new ArgumentOutOfRangeException(
                nameof(radius),
                "Float radius must be finite and non-negative."
            );

        if (
            !float.IsFinite(movement_speed)
            || movement_speed <= 0f
        )
            throw new ArgumentOutOfRangeException(
                nameof(movement_speed),
                "Float speed must be finite and greater than zero."
            );

        _Radius = radius;
        _Movement_Speed = movement_speed;
        _Random = new Random(random_seed);

        _Target_Angle = NextRandomAngle(0f, Full_Turn);
        _Transition_Start = GetCirclePosition(_Target_Angle);
        SetNextTransition();
        Offset = _Transition_Start;
    }

    internal void Update(float elapsed_seconds) {
        if (!float.IsFinite(elapsed_seconds) || elapsed_seconds < 0f)
            throw new ArgumentOutOfRangeException(
                nameof(elapsed_seconds),
                "Elapsed time must be finite and non-negative."
            );

        _Elapsed_Transition_Seconds += elapsed_seconds;

        while (_Elapsed_Transition_Seconds >= _Transition_Time_Seconds) {
            _Elapsed_Transition_Seconds -= _Transition_Time_Seconds;
            _Transition_Start = _Transition_End;
            SetNextTransition();
        }

        float transition_alpha =
            _Elapsed_Transition_Seconds / _Transition_Time_Seconds;

        Offset = _Transition_Start.Lerp(
            transition_alpha,
            _Transition_End
        );
    }

    internal Coords2 ApplyTo(
        Coords2 central_position,
        float central_alpha) {

        if (
            !float.IsFinite(central_alpha)
            || central_alpha < 0f
            || central_alpha > 1f
        )
            throw new ArgumentOutOfRangeException(
                nameof(central_alpha),
                "Central alpha must be finite and between zero and one."
            );

        return central_position.Plus(Offset * central_alpha);
    }

    private Vector2 GetNextTarget() {
        float angle_offset = NextRandomAngle(
            Minimum_Target_Angle_Offset,
            Full_Turn
        );

        if (_Random.Next(2) == 0)
            angle_offset *= -1f;

        _Target_Angle += angle_offset;
        return GetCirclePosition(_Target_Angle);
    }

    private void SetNextTransition() {
        do {
            _Transition_End = GetNextTarget();
        }
        while (_Radius > 0f && _Transition_End == _Transition_Start);

        if (_Radius == 0f) {
            _Transition_Time_Seconds = 1f / _Movement_Speed;
            return;
        }

        float transition_distance = Vector2.Distance(
            _Transition_Start,
            _Transition_End
        );
        float movement_units_per_second =
            _Radius * 2f * _Movement_Speed;

        _Transition_Time_Seconds =
            transition_distance / movement_units_per_second;

        if (
            !float.IsFinite(_Transition_Time_Seconds)
            || _Transition_Time_Seconds <= 0f
        )
            throw new InvalidOperationException(
                "Float transition time must be finite and greater than zero."
            );
    }

    private Vector2 GetCirclePosition(float angle) =>
        new(
            MathF.Cos(angle) * _Radius,
            MathF.Sin(angle) * _Radius
        );

    private float NextRandomAngle(float minimum, float maximum) =>
        Float_Functions_Extension.Lerp(
            _Random.NextSingle(),
            minimum,
            maximum
        );
}
