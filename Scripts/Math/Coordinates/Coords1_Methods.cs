using System;

using static elemio.Debug_Functions;
using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Coord_Structs {
    internal static bool Equals(this Coords1 these_coords, Coords1 c_other) {

        ExceptionForIncongruentCoordSpace(these_coords, c_other);
        return Equals(these_coords, c_other.F);
    }

    internal static bool Equals(this Coords1 these_coords, float f_other) =>
        these_coords.F == f_other;

    internal static Coords1 Plus(this Coords1 these_coords, Coords1 c_other) {

        ExceptionForIncongruentCoordSpace(these_coords, c_other);
        return Plus(these_coords, c_other.F);
    }

    internal static Coords1 Plus(this Coords1 these_coords, float f_other) =>
        new(
            these_coords.F + f_other,
            these_coords.Coord_Dimension,
            these_coords.Coord_Space
        );

    internal static Coords1 Minus(this Coords1 these_coords, Coords1 c_other) =>
        Plus(these_coords, Times(c_other, -1f));

    internal static Coords1 Minus(this Coords1 these_coords, float f_other) =>
        Plus(these_coords, -f_other);

    internal static Coords1 Times(this Coords1 these_coords, float mult) =>
        new(
            these_coords.F * mult,
            these_coords.Coord_Dimension,
            these_coords.Coord_Space
        );

    internal static Coords1 Divide(this Coords1 these_coords, float divisor) =>
        Times(these_coords, 1f / divisor);

    // For handling coords
    internal static float GetRespectiveCoords1(this Coords1 these_coords) {

        if (these_coords.Coord_Space == CoordSpace.CameraSpace)
            return these_coords.F_Camera_Space;

        else if (these_coords.Coord_Space == CoordSpace.GlobalSpace)
            return these_coords.F_Global_Space;

        throw new Exception(); // Make compiler happy
    }

    internal static Coords2 ProjectAlphaToCoords2(
        this Coords1 alpha,
        Vector2Line v2l) {

        if (alpha.Coord_Space != v2l.Coord_Space)
            throw new Exception("Incongruent Coord_Spaces of arguments passed into function.");

        return alpha.F.ProjectAlphaToCoords2(v2l);
    }
}

// !! new struct "Edge", Direction and Coord1, rotate those not coord1s