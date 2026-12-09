using static elemio.Team_Structs;

namespace elemio;

internal static partial class Icon_Structs {
    internal readonly struct Icon(
        IconData __Icon_Data,
        Team __Team) {

        internal readonly IconData Icon_Data = __Icon_Data;
        internal readonly Team Team = __Team;
    }
}
