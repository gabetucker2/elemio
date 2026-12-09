using System;
using System.Collections.Generic;

namespace elemio;

internal static class Caravan_Handler {
    private static List<Caravan> _Caravans;
    private static bool _Initialized;

    internal static IReadOnlyList<Caravan> Caravans {
        get {
            if (!_Initialized)
                throw new InvalidOperationException(
                    "Caravan_Handler must be initialized before access."
                );

            return _Caravans;
        }
    }

    internal static void Initialize(IEnumerable<Caravan> caravans) {
        ArgumentNullException.ThrowIfNull(caravans);

        if (_Initialized)
            throw new InvalidOperationException(
                "Caravan_Handler cannot be initialized more than once."
            );

        _Caravans = [.. caravans];
        _Initialized = true;
    }

    internal static void Uninitialize() {
        if (!_Initialized)
            throw new InvalidOperationException(
                "Caravan_Handler cannot be uninitialized before initialization."
            );

        _Caravans.Clear();
        _Caravans = null;
        _Initialized = false;
    }
}
