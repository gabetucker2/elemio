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
            left,
            right,
            top,
            bottom;

        internal Coords2
            center,
            lefttop,
            righttop,
            leftbottom,
            rightbottom;

        private void Construct_Size(float _width, float _height) {
            Width = _width;
            Height = _height;
        }

        private static bool coords_constructed = false;
        private void Construct_Coordinates(Coords2 _center, float? _width = null, float? _height = null) {

            // REQUIREMENTS: _width and _height MUST be passed if function called prior to first struct Construct_Size

            float 
                half_width,
                half_height;

            if (_width == null)
                half_width = Width / 2f;
            else
                half_width = (float)_width;

            if (_height == null)
                half_height = Height / 2f;
            else
                half_height = (float)_height;

            Coords2 center_respective = new(_center);
            center = new(
                Coord_Space,
                new Microsoft.Xna.Framework.Vector2(center_respective.X.F, center_respective.Y.F)
            );

            left = new(Coord_Space, Coord_Dimension_Enums.X, center.X.F - half_width);
            right = new(Coord_Space, Coord_Dimension_Enums.X, center.X.F + half_width);
            top = new(Coord_Space, Coord_Dimension_Enums.Y, center.Y.F - half_height);
            bottom = new(Coord_Space, Coord_Dimension_Enums.Y, center.Y.F + half_height);

            lefttop = new(Coord_Space, left, top);
            righttop = new(Coord_Space, right, top);
            leftbottom = new(Coord_Space, left, bottom);
            rightbottom = new(Coord_Space, right, bottom);

            coords_constructed = true;

        }

        private void Construct_All(Coords2 _center, float _width, float _height) {

            Construct_Coordinates(_center, _width, _height); // Must go first
            Construct_Size(_width, _height);

        }

        internal Rectangle Update_Coords(Coords2 _new_center_coords) {

            Construct_Coordinates(_new_center_coords);
            return this;

        }

        internal Rectangle(
            Coords2 _center,
            float _width,
            float _height) {

            Coord_Space = _center.Coord_Space;
            Construct_All(_center, _width, _height);
        }

        internal Rectangle(
            Coord_Space_Enums _Coord_Space,
            Microsoft.Xna.Framework.Vector2 _center,
            float _width,
            float _height) {

            Coord_Space = _Coord_Space;
            Construct_All(new Coords2(Coord_Space, _center), _width, _height);
        }

        internal readonly Rectangle To_Space_As_New(Coord_Space_Enums New_Coord_Space) {
            return new(
                center.To_Space_As_New(New_Coord_Space),
                Width,
                Height
            );
        }

    }

    internal static Microsoft.Xna.Framework.Rectangle To_Xna_Rect(this Rectangle R) {
        Rectangle R_Camera_Space = R.To_Space_As_New(Coord_Space_Enums.Camera_Space);
        return new(
            (int)R_Camera_Space.left.F,
            (int)R_Camera_Space.top.F,
            (int)R_Camera_Space.Width,
            (int)R_Camera_Space.Height
        );
    }

}
