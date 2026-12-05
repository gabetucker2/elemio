namespace elemio;

internal static partial class Shape_Structs {
    internal static Microsoft.Xna.Framework.Rectangle ToXnaRect(this Rectangle rectangle) {
        Rectangle rectangle_camera_space = rectangle.NewWithCoordSpace(CoordSpace.CameraSpace);
        Microsoft.Xna.Framework.Vector2 left_top_screen =
            rectangle_camera_space.Top_Left_Corner.ToScreenVector2();

        return new(
            (int)left_top_screen.X,
            (int)left_top_screen.Y,
            (int)rectangle_camera_space.Width,
            (int)rectangle_camera_space.Height
        );
    }
}
