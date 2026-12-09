using System;
using System.Collections.Generic;

using static elemio.Route_Struct;

namespace elemio;

internal static class Route_Handler {
    private static List<Route> _Routes;
    private static bool _Initialized;

    internal static IReadOnlyList<Route> Routes {
        get {
            if (!_Initialized)
                throw new InvalidOperationException(
                    "Route_Handler must be initialized before access."
                );

            return _Routes;
        }
    }

    internal static void Initialize(IEnumerable<Route> routes) {
        ArgumentNullException.ThrowIfNull(routes);

        if (_Initialized)
            throw new InvalidOperationException(
                "Route_Handler cannot be initialized more than once."
            );

        _Routes = [.. routes];
        _Initialized = true;
    }

    internal static void Uninitialize() {
        if (!_Initialized)
            throw new InvalidOperationException(
                "Route_Handler cannot be uninitialized before initialization."
            );

        _Routes.Clear();
        _Routes = null;
        _Initialized = false;
    }
}
