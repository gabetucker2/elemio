namespace elemio;

internal static partial class Shape_Structs {
    internal static Microsoft.Xna.Framework.Rectangle To_Xna_Rect(this Rectangle R) {
        Rectangle R_Camera_Space = R.To_Space_As_New(CoordSpace.CameraSpace);
        Microsoft.Xna.Framework.Vector2 left_top_screen =
            R_Camera_Space.Top_Left_Corner.To_Screen_Vector2();

        return new(
            (int)left_top_screen.X,
            (int)left_top_screen.Y,
            (int)R_Camera_Space.Width,
            (int)R_Camera_Space.Height
        );
    }
}
