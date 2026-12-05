using System;

using static elemio.Vector2Line_Struct;

namespace elemio;

internal static partial class Coord_Structs {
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
