using System;
using System.Collections.Generic;
using System.Linq;

namespace elemio;

internal static partial class Element_Structs {
    private static readonly Dictionary<string, Element> elems = [];

    internal static T1[] New_T1s(T1 _t1_1, params T1[] _additional_t1s) {
        ArgumentNullException.ThrowIfNull(_additional_t1s);

        if (_additional_t1s.Length > 3)
            throw new ArgumentException("Maximum of four T1 values allowed.", nameof(_additional_t1s));

        T1[] _working_t1s = [_t1_1, .. _additional_t1s];

        return [.. _working_t1s.OrderBy(_v => Array.IndexOf(t1_order, _v))];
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
        oil = new("Oil", "Oleum", New_T1s(earth, water));

    private static readonly T3
        stone = new("Stone", "Lapis", New_T1s(earth, earth, earth));

    private static readonly T4
        vvoid = new("Void", "Aether", New_T1s(fire, earth, water, air));
}
