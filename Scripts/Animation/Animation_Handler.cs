using System;

namespace elemio;

internal sealed class Animation_Handler {

    private enum WindDirection {
        None,
        Up,
        Down
    }

    private const float Tanh_Strength = 2f;

    private readonly AnimationType _Animation_Type;
    private readonly float _Wind_Up_Time_Seconds;
    private readonly float _Wind_Down_Time_Seconds;
    private readonly float _Start_Alpha;
    private readonly float _End_Alpha;

    private float _Progress;
    private WindDirection _Wind_Direction;

    internal float Alpha => Float_Functions_Extension.Lerp(
        GetAnimationProgress(),
        _Start_Alpha,
        _End_Alpha
    );

    internal Animation_Handler(
        AnimationType animation_type,
        float animation_time_seconds,
        float start_alpha,
        float end_alpha)
        : this(
            animation_type,
            animation_time_seconds,
            animation_time_seconds,
            start_alpha,
            end_alpha
        ) { }

    internal Animation_Handler(
        AnimationType animation_type,
        float wind_up_time_seconds,
        float wind_down_time_seconds,
        float start_alpha,
        float end_alpha) {

        ValidateAnimationTime(wind_up_time_seconds, nameof(wind_up_time_seconds));
        ValidateAnimationTime(wind_down_time_seconds, nameof(wind_down_time_seconds));
        ValidateAlpha(start_alpha, nameof(start_alpha));
        ValidateAlpha(end_alpha, nameof(end_alpha));

        _Animation_Type = animation_type;
        _Wind_Up_Time_Seconds = wind_up_time_seconds;
        _Wind_Down_Time_Seconds = wind_down_time_seconds;
        _Start_Alpha = start_alpha;
        _End_Alpha = end_alpha;
        _Progress = 0f;
        _Wind_Direction = WindDirection.None;

        _ = GetAnimationProgress();
    }

    internal void WindUp() =>
        _Wind_Direction = _Progress < 1f
            ? WindDirection.Up
            : WindDirection.None;

    internal void WindDown() =>
        _Wind_Direction = _Progress > 0f
            ? WindDirection.Down
            : WindDirection.None;

    internal void Update(float elapsed_seconds) {
        if (!float.IsFinite(elapsed_seconds) || elapsed_seconds < 0f)
            throw new ArgumentOutOfRangeException(
                nameof(elapsed_seconds),
                "Elapsed time must be finite and non-negative."
            );

        if (_Wind_Direction == WindDirection.None)
            return;

        float animation_time_seconds = _Wind_Direction == WindDirection.Up
            ? _Wind_Up_Time_Seconds
            : _Wind_Down_Time_Seconds;
        float progress_offset = elapsed_seconds / animation_time_seconds;

        if (_Wind_Direction == WindDirection.Up) {
            _Progress += progress_offset;

            if (_Progress >= 1f) {
                _Progress = 1f;
                _Wind_Direction = WindDirection.None;
            }
        }
        else {
            _Progress -= progress_offset;

            if (_Progress <= 0f) {
                _Progress = 0f;
                _Wind_Direction = WindDirection.None;
            }
        }
    }

    private float GetAnimationProgress() {
        switch (_Animation_Type) {
            case AnimationType.Lerp:
            case AnimationType.Rotate:
                return _Progress;

            case AnimationType.Tanh:
                float tanh_strength = MathF.Tanh(Tanh_Strength);
                return (
                    MathF.Tanh(Tanh_Strength * (2f * _Progress - 1f))
                    + tanh_strength
                ) / (2f * tanh_strength);

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(_Animation_Type),
                    _Animation_Type,
                    "Unknown animation type."
                );
        }
    }

    private static void ValidateAlpha(float alpha, string parameter_name) {
        if (!float.IsFinite(alpha) || alpha < 0f || alpha > 1f)
            throw new ArgumentOutOfRangeException(
                parameter_name,
                "Alpha must be finite and between zero and one."
            );
    }

    private static void ValidateAnimationTime(
        float animation_time_seconds,
        string parameter_name) {

        if (!float.IsFinite(animation_time_seconds) || animation_time_seconds <= 0f)
            throw new ArgumentOutOfRangeException(
                parameter_name,
                "Animation time must be finite and greater than zero."
            );
    }

}
