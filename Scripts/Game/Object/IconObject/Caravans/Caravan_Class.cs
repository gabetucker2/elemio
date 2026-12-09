using Microsoft.Xna.Framework;

using static elemio.Coord_Structs;
using static elemio.Direction_Struct;
using static elemio.Element_Structs;
using static elemio.Team_Structs;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal sealed class Caravan : IconObject {
    internal ElementResources Resources { get; }
    internal Vector2Line? Route_Line { get; }

    internal override float GetSpriteRotationRads() => Direction.Rads;

    internal Caravan(
        CoordsTile tile,
        Team team,
        ElementResources resources = null,
        Vector2? resource_location_ratio = null,
        Direction2? direction = null,
        Vector2Line? route_line = null)
        : base(
            tile,
            team,
            team.Icon_Pack_Data.Caravan,
            Client_Settings.caravan_float_radius,
            Client_Settings.caravan_float_speed,
            resource_location_ratio,
            direction
        ) {

        Resources = resources ?? new ElementResources();
        Route_Line = route_line;

        if (Route_Line.HasValue)
            Center = Route_Line.Value.A;
    }
}
