namespace elemio;

internal static partial class Coord_Structs {
    internal struct CoordsTile {

        internal int X { get; private set; }
        internal int Y { get; private set; }
        //internal Building 

        private Coords2? _Coords2;
        internal Coords2 Coords2 {
            get {
                _Coords2 ??= new(
                    X * Server_Settings.gridline_point_spacing,
                    Y * Server_Settings.gridline_point_spacing,
                    CoordSpace.GlobalSpace
                );
                return _Coords2.Value;
            }
        }

        public CoordsTile(int __X, int __Y) {
            X = __X;
            Y = __Y;
        }

    }
}
