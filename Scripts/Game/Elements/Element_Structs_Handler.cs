using System;
using System.Collections.Generic;
using System.Linq;

namespace elemio;

internal static partial class Element_Structs {
    private static readonly Dictionary<string, Element> elems = [];
    private static T1[] t1_order = [];
    private static T1Counter[] T1Counters = [];

    internal static void Initialize(
        T1[] ordered_t1s,
        (T1 Counterer, T1 Countered)[] t1_counters) {

        ArgumentNullException.ThrowIfNull(ordered_t1s);
        ArgumentNullException.ThrowIfNull(t1_counters);

        t1_order = [.. ordered_t1s];
        T1Counters = [
            .. t1_counters.Select(counter =>
                new T1Counter(counter.Counterer, counter.Countered)
            )
        ];
    }

    internal static void Uninitialize() {
        elems.Clear();
        t1_order = [];
        T1Counters = [];
    }

    internal static T1[] NewT1s(T1 t1_1, params T1[] additional_t1s) {
        ArgumentNullException.ThrowIfNull(additional_t1s);

        if (additional_t1s.Length > 3)
            throw new ArgumentException("Maximum of four T1 values allowed.", nameof(additional_t1s));

        T1[] working_t1s = [t1_1, .. additional_t1s];

        return [.. working_t1s.OrderBy(v => Array.IndexOf(t1_order, v))];
    }
}
