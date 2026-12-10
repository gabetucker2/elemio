using System;
using Microsoft.Xna.Framework;

using static elemio.Icon_Structs;
using static elemio.Scene_Structs;
using static elemio.Team_Structs;

namespace elemio;

internal static class Teams_Initializer {

    private static Team
        _Agnostic_Team,
        _Green_Team,
        _Red_Team;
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

    internal static Team Red_Team {
        get {
            ValidateInitialized();
            return _Red_Team;
        }
    }

    internal static void Initialize() {
        if (_Initialized)
            throw new InvalidOperationException(
                "Teams_Initializer cannot be initialized more than once."
            );

        IconPackData icon_pack = IconPack_Handler.Icon_Packs["Adobe"];

        _Agnostic_Team = new(
            "Agnostic",
            Scene_Handler.Active_Scene.Color_Agnostic_Dull,
            Scene_Handler.Active_Scene.Color_Agnostic_Vibrant,
            icon_pack
        );

        _Green_Team = new(
            "Green",
            new Color(0f, 0.3f, 0.3f),
            new Color(0f, 0.6f, 0.6f),
            icon_pack
        );

        _Red_Team = new(
            "Red",
            new Color(0.7f, 0f, 0f),
            new Color(0.75f, 0f, 0f),
            icon_pack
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
