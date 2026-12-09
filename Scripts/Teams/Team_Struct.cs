using Microsoft.Xna.Framework;
using static elemio.Icon_Structs;

namespace elemio;

internal static class Team_Structs {
    internal struct Team(
        string __Name,
        Color __Color_Dull,
        Color __Color_Bright,
        IconPackData __Icon_Pack_Data) {

        // !!! improve later
        internal string Name = __Name;
        internal Color Color_Dull = __Color_Dull;// !!! should outsource to custom color struct
        internal Color Color_Bright = __Color_Bright;
        internal IconPackData Icon_Pack_Data = __Icon_Pack_Data;
    }
}
