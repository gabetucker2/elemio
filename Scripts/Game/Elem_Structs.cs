using System;
using System.Collections.Generic;
using System.Linq;

namespace elemio;

internal static class Elem_Structs {

    // Elem meta
    private static readonly Dictionary<string, Elem> elems = []; // key: string Name_English ; val: Elem elem

    internal readonly struct Elem {
        internal readonly int TN;
        internal readonly T1[] T1s;

        private readonly string _Name_English_First_Cap; // raw name input
        private readonly string _Name_Cryptic_First_Cap; // raw name input

        internal Elem(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap, int _TN, T1[] _T1s) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            this._Name_Cryptic_First_Cap = _Name_Cryptic_First_Cap;

            T1s = _T1s;
            TN = T1s.Length;

            // Crash program if incorrect amount of T1s entered into T2/T3/T4
            if (TN != _TN)
                throw new Exception($"{_TN} '_T1s' expected; {TN} received.");
        }

        internal string Name_English => _Name_English_First_Cap;
        internal string Name_Cryptic => _Name_Cryptic_First_Cap;
        internal string Name_Cryptic_Stylized => _Name_Cryptic_First_Cap.ToUpper().Replace('u', 'v').Replace('U', 'V');

        internal bool Equals(Elem other) {
            return Name_English == other.Name_English;
        }

        internal float Calc_Counter_Mult_Against(Elem _against) { // Return a multiplier to account for this element against that element
            static bool This_Counters_That(T1 _this_t1, T1 _that_t1) {
                foreach (T1_Counter _t1_counter in t1_counters) {
                    if (_t1_counter.Counterer.Elem.Equals(_this_t1) && _t1_counter.Countered.Elem.Equals(_that_t1))
                        return true;
                }
                return false;
            }

            float _working_mult = 1f;
            foreach (T1 _this_t1 in T1s) {
                foreach (T1 _that_t1 in _against.T1s) {
                    if (This_Counters_That(_this_t1, _that_t1))
                        _working_mult += Server_Settings.counter_mult_offset_per_t1;
                    else if (This_Counters_That(_that_t1, _this_t1))
                        _working_mult -= Server_Settings.counter_mult_offset_per_t1;
                }
            }

            return _working_mult;
        }
    }

    // T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1
    // Tier 1 Elements section

    internal readonly struct T1 {
        private const int _TN = 1;

        private readonly string _Name_English_First_Cap;
        private readonly string _Name_Cryptic_First_Cap;

        internal T1(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            this._Name_Cryptic_First_Cap = _Name_Cryptic_First_Cap;

            T1[] _T1s = [this];
            elems.Add(
                _Name_English_First_Cap,
                new Elem(_Name_English_First_Cap, _Name_Cryptic_First_Cap, _TN, _T1s));
        }

        internal Elem Elem => elems[_Name_English_First_Cap];
    }

    private struct T1_Counter(T1 _Counterer, T1 _Countered) {
        internal readonly T1 Counterer => _Counterer;
        internal readonly T1 Countered => _Countered;
    }

    internal static T1[] New_T1s(T1 _t1_1, params T1[] _additional_t1s) {
        ArgumentNullException.ThrowIfNull(_additional_t1s);

        if (_additional_t1s.Length > 3)
            throw new ArgumentException("Maximum of four T1 values allowed.", nameof(_additional_t1s));

        T1[] _working_t1s = [_t1_1, .. _additional_t1s];

        // Sort into fire / earth / air / water uniform order
        return [.. _working_t1s.OrderBy(_v => Array.IndexOf(t1_order, _v))];
    }

    private static readonly T1
        fire = new("Fire", "Ignis"),
        earth = new("Earth", "Terra"),
        air = new("Air", "Aer"),
        water = new("Water", "Aqua");
    private static readonly T1[] t1_order = [fire, earth, air, water];
    private static readonly T1_Counter[] t1_counters = [
        new(fire, earth),
        new(earth, air),
        new(air, water),
        new(water, fire)
    ];

    // T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2
    // Tier 2 Elements section

    internal readonly struct T2 {
        private const int _TN = 2;

        private readonly string _Name_English_First_Cap;

        internal T2(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap, T1[] _T1s) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            elems.Add(
                _Name_English_First_Cap,
                new Elem(_Name_English_First_Cap, _Name_Cryptic_First_Cap, _TN, _T1s));
        }

        internal Elem Elem => elems[_Name_English_First_Cap];
    }

    private static readonly T2
        oil = new("Oil", "Oleum", New_T1s(earth, water));

    // T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3
    // Tier 3 Elements section

    internal readonly struct T3 {
        private const int _TN = 3;

        private readonly string _Name_English_First_Cap;

        internal T3(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap, T1[] _T1s) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            elems.Add(
                _Name_English_First_Cap,
                new Elem(_Name_English_First_Cap, _Name_Cryptic_First_Cap, _TN, _T1s));
        }

        internal Elem Elem => elems[_Name_English_First_Cap];
    }

    private static readonly T3
        stone = new("Stone", "Lapis", New_T1s(earth, earth, earth));

    // T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4
    // Tier 4 Elements section

    internal readonly struct T4 {
        private const int _TN = 4;

        private readonly string _Name_English_First_Cap;

        internal T4(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap, T1[] _T1s) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            elems.Add(
                _Name_English_First_Cap,
                new Elem(_Name_English_First_Cap, _Name_Cryptic_First_Cap, _TN, _T1s));
        }

        internal Elem Elem => elems[_Name_English_First_Cap];
    }

    private static readonly T4
        vvoid = new("Void", "Aether", New_T1s(fire, earth, water, air));

}

