using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Map_Focus {
    private static IconObject _Focused_Icon_Object;
    private static IconObject _Hovered_Icon_Object;

    internal static IconObject Focused_Icon_Object => _Focused_Icon_Object;
    internal static IconObject Hovered_Icon_Object => _Hovered_Icon_Object;
    internal static Building Focused_Building =>
        _Focused_Icon_Object as Building;

    internal static void Update() {
        Coords2 mouse_position = Mouse_Handler.GetPosition(
            CoordSpace.GlobalSpace
        );
        UpdateHoveredIconObject(mouse_position);

        if (!Controls_Handler.ClickCompleted(Client_Settings.focus))
            return;

        _Focused_Icon_Object = ReferenceEquals(
            _Hovered_Icon_Object,
            _Focused_Icon_Object
        )
            ? null
            : _Hovered_Icon_Object;
    }

    internal static bool IsFocused(IconObject icon_object) =>
        ReferenceEquals(icon_object, _Focused_Icon_Object);

    internal static bool IsHovered(IconObject icon_object) =>
        ReferenceEquals(icon_object, _Hovered_Icon_Object);

    private static bool IsWithinHoverRadius(
        IconObject icon_object,
        Coords2 mouse_position) {

        float mouse_hover_radius = GetHoverRadius(icon_object);
        float mouse_hover_radius_squared =
            mouse_hover_radius * mouse_hover_radius;

        return Vector2.DistanceSquared(
            icon_object.Center.V2,
            mouse_position.V2
        ) <= mouse_hover_radius_squared;
    }

    internal static void Reset() {
        _Focused_Icon_Object = null;
        _Hovered_Icon_Object = null;
    }

    private static void UpdateHoveredIconObject(Coords2 mouse_position) {
        if (
            _Hovered_Icon_Object is not null
            && IsWithinHoverRadius(_Hovered_Icon_Object, mouse_position)
        )
            return;

        _Hovered_Icon_Object = GetHoveredIconObject(mouse_position);
    }

    private static IconObject GetHoveredIconObject(Coords2 mouse_position) {
        IconObject hovered_icon = null;
        float nearest_distance_squared = float.PositiveInfinity;

        foreach (Building building in Building_Handler.Buildings)
            SelectIfNearer(building, mouse_position, ref hovered_icon, ref nearest_distance_squared);

        foreach (Caravan caravan in Caravan_Handler.Caravans)
            SelectIfNearer(caravan, mouse_position, ref hovered_icon, ref nearest_distance_squared);

        return hovered_icon;
    }

    private static void SelectIfNearer(
        IconObject candidate,
        Coords2 mouse_position,
        ref IconObject hovered_icon,
        ref float nearest_distance_squared) {

        float distance_squared = Vector2.DistanceSquared(
            candidate.Center.V2,
            mouse_position.V2
        );
        float hover_radius = GetHoverRadius(candidate);
        float hover_radius_squared = hover_radius * hover_radius;

        if (
            distance_squared <= hover_radius_squared
            && distance_squared <= nearest_distance_squared
        ) {
            nearest_distance_squared = distance_squared;
            hovered_icon = candidate;
        }
    }

    private static float GetHoverRadius(IconObject icon_object) =>
        icon_object switch {
            Building => Client_Settings.mouse_hover_building_radius,
            Caravan => Client_Settings.mouse_hover_caravan_radius,
            _ => throw new System.ArgumentOutOfRangeException(
                nameof(icon_object)
            )
        };
}
