using System;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Shape_Structs {

    internal struct Rectangle {

        internal Coord_Space_Enums Coord_Space;

        internal float Width {
            readonly get {
                if (!coords_constructed) {
                    throw new Exception("Attempted to fetch width before constructing coordinates.");
                }
                return field;
            }
            private set;
        }

        internal float Height {
            readonly get {
                if (!coords_constructed) {
                    throw new Exception("Attempted to fetch height before constructing coordinates.");
                }
                return field;
            }
            private set;
        }

        internal Coords1
            Left,
            Right,
            Top,
            Bottom;

        internal Coords2
            Center,
            Left_Top,
            Right_Top,
            Left_Bottom,
            Right_Bottom;

        private void Construct_Size(float _Width, float _Height) {
            Width = _Width;
            Height = _Height;
        }

        private static bool coords_constructed = false;
        private void Construct_Coordinates(Coords2 _Center, float? _Width = null, float? _Height = null) {

            // REQUIREMENTS: _Width and _Height MUST be passed if function called prior to first struct Construct_Size

            float
                half_width,
                half_height;

            if (_Width == null)
                half_width = Width / 2f;
            else
                half_width = (float)_Width / 2f;

            if (_Height == null)
                half_height = Height / 2f;
            else
                half_height = (float)_Height / 2f;

            Coords2 center_respective = new(_Center);
            Center = new(
                Coord_Space,
                new Microsoft.Xna.Framework.Vector2(center_respective.X.F, center_respective.Y.F)
            );

            Left = new(Coord_Space, Coord_Dimension_Enums.X, Center.X.F - half_width);
            Right = new(Coord_Space, Coord_Dimension_Enums.X, Center.X.F + half_width);

            float toward_top = Coord_Space switch {
                Coord_Space_Enums.Global_Space => half_height,
                Coord_Space_Enums.Camera_Space => -half_height,
                _ => throw new ArgumentOutOfRangeException(nameof(Coord_Space))
            };

            Top = new(Coord_Space, Coord_Dimension_Enums.Y, Center.Y.F + toward_top);
            Bottom = new(Coord_Space, Coord_Dimension_Enums.Y, Center.Y.F - toward_top);

            Left_Top = new(Coord_Space, Left, Top);
            Right_Top = new(Coord_Space, Right, Top);
            Left_Bottom = new(Coord_Space, Left, Bottom);
            Right_Bottom = new(Coord_Space, Right, Bottom);

            coords_constructed = true;

        }

        private void Construct_All(Coords2 _Center, float _Width, float _Height) {

            Construct_Coordinates(_Center, _Width, _Height); // Must go first
            Construct_Size(_Width, _Height);

        }

        internal Rectangle Update_Coords(Coords2 _new_center_coords) {

            Construct_Coordinates(_new_center_coords);
            return this;

        }

        internal Rectangle(
            Coords2 _Center,
            float _Width,
            float _Height) {

            Coord_Space = _Center.Coord_Space;
            Construct_All(_Center, _Width, _Height);
        }

        internal Rectangle(
            Coord_Space_Enums _Coord_Space,
            Microsoft.Xna.Framework.Vector2 _Center,
            float _Width,
            float _Height) {

            Coord_Space = _Coord_Space;
            Construct_All(new Coords2(Coord_Space, _Center), _Width, _Height);
        }

        internal readonly Rectangle To_Space_As_New(Coord_Space_Enums New_Coord_Space) {
            return new(
                Center.To_Space_As_New(New_Coord_Space),
                Width,
                Height
            );
        }

    }

    internal static Microsoft.Xna.Framework.Rectangle To_Xna_Rect(this Rectangle R) {
        Rectangle R_Camera_Space = R.To_Space_As_New(Coord_Space_Enums.Camera_Space);

        float viewport_center_x = Camera_Handler.Main_Camera.Camera_Rect.Width / 2f;
        float viewport_center_y = Camera_Handler.Main_Camera.Camera_Rect.Height / 2f;

        return new(
            (int)(R_Camera_Space.Left.F + viewport_center_x),
            (int)(R_Camera_Space.Top.F + viewport_center_y),
            (int)R_Camera_Space.Width,
            (int)R_Camera_Space.Height
        );
    }

}
