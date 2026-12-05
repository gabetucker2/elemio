using System;
using System.Collections.Generic;
using System.Linq;

namespace elemio;

internal static partial class Element_Structs {
    private static readonly Dictionary<string, Element> elems = [];

    internal static T1[] NewT1s(T1 t1_1, params T1[] additional_t1s) {
        ArgumentNullException.ThrowIfNull(additional_t1s);

        if (additional_t1s.Length > 3)
            throw new ArgumentException("Maximum of four T1 values allowed.", nameof(additional_t1s));

        T1[] working_t1s = [t1_1, .. additional_t1s];

        return [.. working_t1s.OrderBy(v => Array.IndexOf(t1_order, v))];
    }

    private static readonly T1
        fire = new("Fire", "Ignis"),
        earth = new("Earth", "Terra"),
        air = new("Air", "Aer"),
        water = new("Water", "Aqua");

    private static readonly T1[] t1_order = [fire, earth, air, water];
    private static readonly T1Counter[] T1Counters = [
        new(fire, earth),
        new(earth, air),
        new(air, water),
        new(water, fire)
    ];

    private static readonly T2
        oil = new("Oil", "Oleum", NewT1s(earth, water));

    private static readonly T3
        stone = new("Stone", "Lapis", NewT1s(earth, earth, earth));

    private static readonly T4
        vvoid = new("Void", "Aether", NewT1s(fire, earth, water, air));
}
