using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Map_Focus {

    private static Building _Focused_Building;
    private static bool _Focus_Button_Was_Down;

    internal static Building Focused_Building => _Focused_Building;

    internal static void Update() {
        bool focus_button_is_down = Mouse_Handler.IsButtonDown(
            Client_Settings.focus
        );
        bool focus_button_was_released =
            !focus_button_is_down
            && _Focus_Button_Was_Down;

        _Focus_Button_Was_Down = focus_button_is_down;

        if (!focus_button_was_released)
            return;

        Coords2 mouse_position = Mouse_Handler.GetPosition(CoordSpace.GlobalSpace);
        Building clicked_building = GetHoveredBuilding(mouse_position);

        _Focused_Building = ReferenceEquals(clicked_building, _Focused_Building)
            ? null
            : clicked_building;
    }

    internal static bool IsFocused(Building building) =>
        ReferenceEquals(building, _Focused_Building);

    internal static bool IsHovered(
        Building building,
        Coords2 mouse_position) {

        float mouse_hover_radius_squared =
            Client_Settings.mouse_hover_radius
            * Client_Settings.mouse_hover_radius;

        return Vector2.DistanceSquared(
            building.Tile.Coords2.V2,
            mouse_position.V2
        ) <= mouse_hover_radius_squared;
    }

    internal static void Reset() {
        _Focused_Building = null;
        _Focus_Button_Was_Down = false;
    }

    private static Building GetHoveredBuilding(Coords2 mouse_position) {
        Building hovered_building = null;
        float nearest_distance_squared =
            Client_Settings.mouse_hover_radius
            * Client_Settings.mouse_hover_radius;

        foreach (Building building in Building_Handler.Buildings) {
            float distance_squared = Vector2.DistanceSquared(
                building.Tile.Coords2.V2,
                mouse_position.V2
            );

            if (distance_squared <= nearest_distance_squared) {
                nearest_distance_squared = distance_squared;
                hovered_building = building;
            }
        }

        return hovered_building;
    }

}
