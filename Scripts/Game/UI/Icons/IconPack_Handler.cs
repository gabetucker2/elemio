using System;
using System.Collections.Generic;

using static elemio.Icon_Structs;

namespace elemio;

// !!! review
internal static class IconPack_Handler {

    internal static Dictionary<string, IconPackData> _Icon_Packs;
    private static bool _Initialized;

    public static Dictionary<string, IconPackData> Icon_Packs {
        get {
            if (!_Initialized)
                throw new InvalidOperationException(
                    "IconPack_Handler must be initialized before accessing icon packs."
                );

            return _Icon_Packs;
        }
    }

    internal static void Initialize(IEnumerable<IconPackData> icon_packs) {
        ArgumentNullException.ThrowIfNull(icon_packs);

        if (_Initialized)
            throw new InvalidOperationException(
                "IconPack_Handler cannot be initialized more than once."
            );

        Dictionary<string, IconPackData> icon_packs_by_name = new(
            StringComparer.Ordinal
        );

        foreach (IconPackData icon_pack in icon_packs) {
            if (string.IsNullOrWhiteSpace(icon_pack.Name))
                throw new InvalidOperationException(
                    "Icon packs must have a non-empty name."
                );

            if (!icon_packs_by_name.TryAdd(icon_pack.Name, icon_pack))
                throw new InvalidOperationException(
                    $"Duplicate icon pack name: {icon_pack.Name}"
                );
        }

        _Icon_Packs = icon_packs_by_name;
        _Initialized = true;
    }

    internal static void Uninitialize() {
        if (!_Initialized)
            throw new InvalidOperationException(
                "IconPack_Handler cannot be uninitialized before initialization."
            );

        _Icon_Packs.Clear();
        _Icon_Packs = null;
        _Initialized = false;
    }

}
