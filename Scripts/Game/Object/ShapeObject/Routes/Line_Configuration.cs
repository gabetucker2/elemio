using System;

namespace elemio;

internal readonly struct LineConfiguration {
    internal LineType Line_Type { get; }
    internal float Buffer_Shrink { get; }
    internal float Thickness { get; }
    internal float Dash_Length { get; }
    internal float Dash_Spacing { get; }

    internal LineConfiguration(
        LineType line_type,
        float buffer_shrink,
        float thickness,
        float dash_length,
        float dash_spacing) {

        ValidateNonnegativeFinite(buffer_shrink, nameof(buffer_shrink));
        ValidateNonnegativeFinite(thickness, nameof(thickness));
        ValidateNonnegativeFinite(dash_length, nameof(dash_length));
        ValidateNonnegativeFinite(dash_spacing, nameof(dash_spacing));

        if (dash_length == 0f && dash_spacing == 0f)
            throw new ArgumentException(
                "Dash length and dash spacing cannot both be zero."
            );

        Line_Type = dash_length == 0f
            ? LineType.Dotted
            : dash_spacing == 0f
                ? LineType.Solid
                : line_type;
        Buffer_Shrink = buffer_shrink;
        Thickness = thickness;
        Dash_Length = dash_length;
        Dash_Spacing = dash_spacing;
    }

    private static void ValidateNonnegativeFinite(
        float value,
        string parameter_name) {

        if (!float.IsFinite(value) || value < 0f)
            throw new ArgumentOutOfRangeException(parameter_name);
    }
}
