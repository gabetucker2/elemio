internal enum Coord_Space_Enums {
    Camera_Space, // Camera-centered; +X right, +Y down for MonoGame rendering
    Global_Space, // World coordinates; +X right, +Y up
    Agnostic_Space // Use ONLY when the Coords are going to be deconstructed soon
}

internal enum Coord_Dimension_Enums {
    X,
    Y
}
