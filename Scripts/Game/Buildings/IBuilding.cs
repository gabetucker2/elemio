using static elemio.Coord_Structs;
using static elemio.Element_Structs;
using static elemio.Icon_Structs;

namespace elemio;

internal interface IBuilding {
    internal BuildingType Building_Type { get; }
    internal CoordsTile Tile { get; }
    internal ElementResources Resources { get; }
    internal Icon Icon { get; }
}
