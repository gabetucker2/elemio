using static elemio.Coord_Structs;

namespace elemio;

public static class Shape_Structs {

    internal struct Rectangle {

        public Coord_Space_Enums Coord_Space;

        public float
            width,
            height;

        public Coords1
            left,
            right,
            top,
            bottom;

        public Coords2
            center,
            lefttop,
            righttop,
            leftbottom,
            rightbottom;

        private void Construct_Coordinates(Coords2 _center, float _width, float _height) {

            width = _width;
            height = _height;

            float half_width = width / 2f;
            float half_height = height / 2f;

            Coords2 center_respective = new(Coord_Space, _center);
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

        }

        internal Rectangle(Coord_Space_Enums _Coord_Space,
            Coords2 _center,
            float _width,
            float _height) {

            Coord_Space = _Coord_Space;
            Construct_Coordinates(_center, _width, _height);
        }

        internal Rectangle(
            Coord_Space_Enums _Coord_Space,
            Microsoft.Xna.Framework.Vector2 _center,
            float _width,
            float _height) {

            Coord_Space = _Coord_Space;
            Construct_Coordinates(new Coords2(Coord_Space, _center), _width, _height);
        }

    }

    internal static Microsoft.Xna.Framework.Rectangle To_Xna_Rect(this Rectangle R) {
        return new(
            (int)R.left.F,
            (int)R.top.F,
            (int)R.width,
            (int)R.height
        );
    }

}
