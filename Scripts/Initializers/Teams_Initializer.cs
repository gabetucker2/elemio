using System;
using Microsoft.Xna.Framework;

using static elemio.Icon_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal static class Teams_Initializer {

    private static Team _Agnostic_Team;
    private static Team _Green_Team;
    private static bool _Initialized;

    internal static Team Agnostic_Team {
        get {
            ValidateInitialized();
            return _Agnostic_Team;
        }
    }

    internal static Team Green_Team {
        get {
            ValidateInitialized();
            return _Green_Team;
        }
    }

    internal static void Initialize() {
        if (_Initialized)
            throw new InvalidOperationException(
                "Teams_Initializer cannot be initialized more than once."
            );

        IconPack icon_pack = IconPack_Handler.Icon_Packs["Adobe"];

        _Agnostic_Team = new(
            "Agnostic",
            new(0.1f, 0.1f, 0.2f),
            icon_pack.Village,
            icon_pack.Checkpoint,
            icon_pack.City
        );

        _Green_Team = new(
            "Green",
            new Color(0f, 0.2f, 0.2f),
            icon_pack.Village,
            icon_pack.Checkpoint,
            icon_pack.City
        );

        _Initialized = true;
    }

    internal static void Uninitialize() {
        if (!_Initialized)
            throw new InvalidOperationException(
                "Teams_Initializer cannot be uninitialized before initialization."
            );

        _Agnostic_Team = default;
        _Green_Team = default;
        _Initialized = false;
    }

    private static void ValidateInitialized() {
        if (!_Initialized)
            throw new InvalidOperationException(
                "Teams_Initializer must be initialized before accessing teams."
            );
    }

}
