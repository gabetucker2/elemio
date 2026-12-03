using System;

using static elemio.Coord_Structs;

namespace elemio;

internal static partial class Shape_Structs {
    internal struct Circle : IShape {

        internal CoordSpace Coord_Space;
        internal Coords2 Center;
        internal float Radius;

        private void Construct_Other(float _Radius) {

            Radius = _Radius;

        }

        internal Circle(
            Coords2 _Center,
            float _Radius) {

            Center = _Center;
            Coord_Space = Center.Coord_Space;
            Construct_Other(_Radius);

        }

        internal Circle(
            CoordSpace _Coord_Space,
            Microsoft.Xna.Framework.Vector2 _Center,
            float _Radius) {

            Coord_Space = _Coord_Space;
            Center = new(Coord_Space, _Center);
            Construct_Other(_Radius);

        }
    }
}
