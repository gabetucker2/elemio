using System;

using System.Collections.Generic;

using static elemio.Coord_Structs;
using static elemio.Icon_Structs;
using static elemio.Team_Structs;
using static elemio.Client_Settings;
using static elemio.Element_Structs;

namespace elemio;

internal abstract class Building : IBuilding {

    internal BuildingType Building_Type;
    internal CoordsTile Tile;
    internal ElementResources Resources;
    internal Icon Icon;
    internal readonly Animation_Handler Icon_Focus_Animation = new(
        icon_focus_animation_type,
        icon_focus_wind_up_time_seconds,
        icon_focus_wind_down_time_seconds,
        0f,
        1f
    );
    internal readonly Animation_Handler Peripheral_Offset_Animation = new(
        icon_focus_animation_type,
        icon_focus_wind_up_time_seconds,
        icon_focus_wind_down_time_seconds,
        0f,
        1f
    );
    internal readonly List<IPeripheral_Animation> Peripheral_Animations;
    internal bool Icon_Is_Hovered { get; private set; }
    internal bool Icon_Is_Focused { get; private set; }

    protected Building(
        BuildingType __Building_Type,
        CoordsTile __Tile,
        Team __Team,
        ElementResources __Element_Resources = null) {

        Tile = __Tile;
        Building_Type = __Building_Type;
        Peripheral_Animations = [
            new Animation_Focus_Float(
                building_float_radius * Server_Settings.gridline_point_spacing,
                building_float_speed,
                GetAnimationSeed(Tile)
            )
        ];

        Resources = __Element_Resources ?? new ElementResources();

        IconData icon_data = Building_Type switch {
            BuildingType.Village => __Team.Icon_Pack_Data.Village,
            BuildingType.Checkpoint => __Team.Icon_Pack_Data.Checkpoint,
            BuildingType.City => __Team.Icon_Pack_Data.City,
            _ => throw new Exception(),
        };

        Icon = new(icon_data, __Team);
    }

    internal void UpdatePeripheralAnimations(float elapsed_seconds) {
        foreach (IPeripheral_Animation animation in Peripheral_Animations)
            animation.Update(elapsed_seconds);
    }

    internal void SetIconHovered(bool is_hovered) =>
        Icon_Is_Hovered = is_hovered;

    internal void SetIconFocused(bool is_focused) =>
        Icon_Is_Focused = is_focused;

    internal Coords2 GetAnimationPosition() {
        Coords2 animation_position = GetCentralAnimationPosition();

        foreach (IPeripheral_Animation animation in Peripheral_Animations)
            animation_position = animation.ApplyTo(
                animation_position,
                Peripheral_Offset_Animation.Alpha
            );

        return animation_position;
    }

    private Coords2 GetCentralAnimationPosition() =>
        Tile.Coords2;

    private static int GetAnimationSeed(CoordsTile tile) =>
        unchecked(
            tile.X * 73856093
            ^ tile.Y * 19349663
            ^ 83492791
        );

    BuildingType IBuilding.Building_Type => Building_Type;
    CoordsTile IBuilding.Tile => Tile;
    ElementResources IBuilding.Resources => Resources;
    Icon IBuilding.Icon => Icon;

}
