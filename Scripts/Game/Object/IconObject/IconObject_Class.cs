using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

using static elemio.Client_Settings;
using static elemio.Coord_Structs;
using static elemio.Corner_Struct;
using static elemio.Direction_Struct;
using static elemio.Edge_Struct;
using static elemio.Icon_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal abstract class IconObject : ShapeObject {
    private const uint Float_Animation_Random_Stream = 0xF10A7A11u;

    internal CoordsTile Tile { get; }
    internal Icon Icon { get; }

    internal float Width { get; }
    internal float Height { get; }
    internal float Width_Half => Width / 2f;
    internal float Height_Half => Height / 2f;
    internal float Current_Width => Width * GetFocusScale();
    internal float Current_Height => Height * GetFocusScale();

    internal Vector2 Resource_Location_Ratio { get; }
    internal Vector2 Resource_Location_Offset { get; }

    internal IReadOnlyList<AnimationIcon> Animation_Icons => _Animation_Icons;
    internal IReadOnlyList<Vector2> Animation_Icon_Offset_Ratios =>
        _Animation_Icon_Offset_Ratios;
    internal IReadOnlyList<Vector2> Animation_Icon_Offsets =>
        _Animation_Icon_Offsets;

    internal readonly Animation_Handler Icon_Focus_Animation = new(
        icon_focus_animation_type,
        icon_focus_wind_up_time_seconds,
        icon_focus_wind_down_time_seconds,
        0f,
        1f
    );
    internal readonly Animation_Handler Peripheral_Offset_Animation = new(
        icon_float_animation_type,
        icon_focus_wind_up_time_seconds,
        icon_focus_wind_down_time_seconds,
        0f,
        1f
    );
    internal readonly List<IPeripheral_Animation> Peripheral_Animations;

    internal bool Icon_Is_Hovered { get; private set; }
    internal bool Icon_Is_Focused { get; private set; }

    private readonly List<AnimationIcon> _Animation_Icons = [];
    private readonly List<Vector2> _Animation_Icon_Offset_Ratios = [];
    private readonly List<Vector2> _Animation_Icon_Offsets = [];

    internal Corner Top_Left_Corner => GetCorner(-1f, 1f);
    internal Corner Top_Right_Corner => GetCorner(1f, 1f);
    internal Corner Bottom_Left_Corner => GetCorner(-1f, -1f);
    internal Corner Bottom_Right_Corner => GetCorner(1f, -1f);

    internal Edge Left_Edge => GetEdge(-1f, 0f, new Direction2(0f, 1f));
    internal Edge Right_Edge => GetEdge(1f, 0f, new Direction2(0f, 1f));
    internal Edge Top_Edge => GetEdge(0f, 1f, new Direction2(1f, 0f));
    internal Edge Bottom_Edge => GetEdge(0f, -1f, new Direction2(1f, 0f));

    protected IconObject(
        CoordsTile tile,
        Team team,
        IconData icon_data,
        float float_radius,
        float float_speed,
        Vector2? resource_location_ratio = null,
        Direction2? direction = null)
        : base(tile.Coords2, direction) {

        Tile = tile;
        Icon = new(icon_data, team);

        float max_texture_dimension = Math.Max(
            icon_data.Texture.Width,
            icon_data.Texture.Height
        );
        float world_texture_scale =
            Server_Settings.gridline_point_spacing
            * icon_default_scale_factor
            / max_texture_dimension;

        Width = icon_data.Texture.Width * world_texture_scale;
        Height = icon_data.Texture.Height * world_texture_scale;

        Resource_Location_Ratio =
            resource_location_ratio ?? icon_data.Resource_Location_Ratio;
        Resource_Location_Offset = ConvertOffsetRatio(
            Resource_Location_Ratio
        );

        Peripheral_Animations = [
            new Animation_Focus_Float(
                float_radius * Server_Settings.gridline_point_spacing,
                float_speed,
                GetAnimationSeed(tile)
            )
        ];

        foreach (
            AnimationIconDefinition definition
            in icon_data.Animation_Icons
        ) {
            Vector2 converted_offset = ConvertOffsetRatio(
                definition.Offset_Ratio
            );

            _Animation_Icon_Offset_Ratios.Add(definition.Offset_Ratio);
            _Animation_Icon_Offsets.Add(converted_offset);
            AnimationIcon animation_icon = new(
                new Icon(definition.Icon_Data, team),
                definition.Offset_Ratio,
                converted_offset,
                definition.Animation_Type,
                definition.Rotation,
                definition.Rotations_Per_Second,
                tile.Coords2,
                Direction
            );
            _Animation_Icons.Add(animation_icon);
            AddChild(animation_icon);
            animation_icon.Center = GetAnimationIconPosition(
                animation_icon
            );
        }
    }

    internal virtual void Update(float elapsed_seconds) {
        bool is_focus_animation_active = Icon_Is_Focused || Icon_Is_Hovered;
        bool is_peripheral_animation_active =
            Icon_Is_Hovered && !Icon_Is_Focused;

        if (is_focus_animation_active)
            Icon_Focus_Animation.WindUp();
        else
            Icon_Focus_Animation.WindDown();

        if (is_peripheral_animation_active)
            Peripheral_Offset_Animation.WindUp();
        else
            Peripheral_Offset_Animation.WindDown();

        Icon_Focus_Animation.Update(elapsed_seconds);
        Peripheral_Offset_Animation.Update(elapsed_seconds);

        if (is_peripheral_animation_active) {
            foreach (IPeripheral_Animation animation in Peripheral_Animations)
                animation.Update(elapsed_seconds);
        }

        float animation_elapsed_seconds = elapsed_seconds * (
            Icon_Is_Hovered || Icon_Is_Focused
                ? float_animation_speed_factor
                : 1f
        );

        foreach (AnimationIcon animation_icon in _Animation_Icons) {
            animation_icon.Update(animation_elapsed_seconds);
            animation_icon.Center = GetAnimationIconPosition(animation_icon);
            animation_icon.Direction = Direction.RotateByRads(
                animation_icon.Rotation_Rads
            );
        }
    }

    internal void SetIconHovered(bool is_hovered) =>
        Icon_Is_Hovered = is_hovered;

    internal void SetIconFocused(bool is_focused) =>
        Icon_Is_Focused = is_focused;

    internal Coords2 GetAnimationPosition() {
        Coords2 animation_position = Center;

        foreach (IPeripheral_Animation animation in Peripheral_Animations) {
            animation_position = animation.ApplyTo(
                animation_position,
                Peripheral_Offset_Animation.Alpha
            );
        }

        return animation_position;
    }

    internal Coords2 GetAnimationIconPosition(AnimationIcon animation_icon) =>
        GetAnimationPosition().Plus(
            TransformOffset(animation_icon.Offset)
        );

    internal Coords2 GetResourceLocation() =>
        GetAnimationPosition().Plus(
            TransformOffset(Resource_Location_Offset)
        );

    internal float GetFocusScale() => Float_Functions_Extension.Lerp(
        Icon_Focus_Animation.Alpha,
        1f,
        icon_focus_upscale_factor
    );

    private Vector2 ConvertOffsetRatio(Vector2 offset_ratio) =>
        new(offset_ratio.X * Width_Half, offset_ratio.Y * Height_Half);

    private Vector2 TransformOffset(Vector2 offset) =>
        (offset * GetFocusScale()).RotateByD2(
            Vector2.Zero,
            GetLocalRotation()
        );

    private Corner GetCorner(float x_ratio, float y_ratio) =>
        new(
            GetAnimationPosition(),
            new Vector2(
                x_ratio * Current_Width / 2f,
                y_ratio * Current_Height / 2f
            ),
            GetLocalRotation()
        );

    private Edge GetEdge(
        float x_ratio,
        float y_ratio,
        Direction2 local_direction) =>
        new(
            GetAnimationPosition(),
            new Vector2(
                x_ratio * Current_Width / 2f,
                y_ratio * Current_Height / 2f
            ),
            local_direction,
            GetLocalRotation()
        );

    internal virtual float GetSpriteRotationRads() =>
        Direction.Rads - Server_Settings.Default_Direction.Rads;

    internal float GetProjectedRadius(Vector2 axis) {
        Vector2 local_x = GetLocalRotation().Delta;
        Vector2 local_y = GetLocalRotation().Perpendicular().Delta;

        return MathF.Abs(Vector2.Dot(axis, local_x)) * Width_Half
            + MathF.Abs(Vector2.Dot(axis, local_y)) * Height_Half;
    }

    private Direction2 GetLocalRotation() =>
        new(GetSpriteRotationRads(), AngleType.Radian);

    private static int GetAnimationSeed(CoordsTile tile) =>
        Random_Seed.DeriveInt(
            Float_Animation_Random_Stream,
            tile.X,
            tile.Y
        );
}
