using Microsoft.Xna.Framework;
using static elemio.Icon_Structs;

namespace elemio;

internal static class Team_Structs {
    internal struct Team(
        string __Name,
        Color __Color,
        Icon __Icon_Village,
        Icon __Icon_Checkpoint,
        Icon __Icon_City) {

        // !!! improve later
        internal string Name = __Name;
        internal Color Color = __Color; // !!! should outsource to custom color struct
        internal Icon
            Icon_Village = __Icon_Village,
            Icon_Checkpoint = __Icon_Checkpoint,
            Icon_City = __Icon_City;
    }
}
