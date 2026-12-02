using System;
using System.Collections.Generic;
using System.Linq;

namespace elemio;

public static class Elem_Structs
{

    // Elem meta
    private static readonly Dictionary<string, Elem> elems = []; // key: string Name_English ; val: Elem elem

    public readonly struct Elem {
        public readonly int TN;
        public readonly T1[] T1s;

        private readonly string _name_english_first_cap; // raw name input
        private readonly string _name_cryptic_first_cap; // raw name input

        internal Elem(string _name_english_first_cap, string _name_cryptic_first_cap, int _tn, T1[] _t1s)
        {
            this._name_english_first_cap = _name_english_first_cap;
            this._name_cryptic_first_cap = _name_cryptic_first_cap;

            T1s = _t1s;
            TN = T1s.Length;

            // Crash program if incorrect amount of T1s entered into T2/T3/T4
            if (TN != _tn)
                throw new Exception($"{_tn} '_t1s' expected; {TN} received.");
        }

        public string Name_English => _name_english_first_cap;
        public string Name_Cryptic => _name_cryptic_first_cap;
        public string Name_Cryptic_Stylized => _name_cryptic_first_cap.ToUpper().Replace('u', 'v').Replace('U', 'V');

        public bool Equals(Elem other) {
            return Name_English == other.Name_English;
        }

        public float Calc_Counter_Mult_Against(Elem _against) // Return a multiplier to account for this element against that element
        {
            static bool This_Counters_That(T1 _this_t1, T1 _that_t1)
            {
                foreach (T1_Counter _t1_counter in t1_counters)
                {
                    if (_t1_counter.Counterer.Elem.Equals(_this_t1) && _t1_counter.Countered.Elem.Equals(_that_t1))
                        return true;
                }
                return false;
            }

            float _working_mult = 1f;
            foreach (T1 _this_t1 in T1s)
            {
                foreach (T1 _that_t1 in _against.T1s)
                {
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

    public readonly struct T1
    {
        private const int _tn = 1;

        private readonly string _name_english_first_cap;
        private readonly string _name_cryptic_first_cap;

        internal T1(string _name_english_first_cap, string _name_cryptic_first_cap)
        {
            this._name_english_first_cap = _name_english_first_cap;
            this._name_cryptic_first_cap = _name_cryptic_first_cap;

            T1[] _t1s = [this];
            elems.Add(
                _name_english_first_cap,
                new Elem(_name_english_first_cap, _name_cryptic_first_cap, _tn, _t1s));
        }

        public Elem Elem => elems[_name_english_first_cap];
    }

    private struct T1_Counter(T1 _counterer, T1 _countered)
    {
        public readonly T1 Counterer => _counterer;
        public readonly T1 Countered => _countered;
    }

    public static T1[] New_T1s(T1 _t1_1, params T1[] _additional_t1s)
    {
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

    public readonly struct T2
    {
        private const int _tn = 2;

        private readonly string _name_english_first_cap;

        internal T2(string _name_english_first_cap, string _name_cryptic_first_cap, T1[] _t1s)
        {
            this._name_english_first_cap = _name_english_first_cap;
            elems.Add(
                _name_english_first_cap,
                new Elem(_name_english_first_cap, _name_cryptic_first_cap, _tn, _t1s));
        }

        public Elem Elem => elems[_name_english_first_cap];
    }

    private static readonly T2
        oil = new("Oil", "Oleum", New_T1s(earth,water));

    // T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3
    // Tier 3 Elements section

    public readonly struct T3
    {
        private const int _tn = 3;

        private readonly string _name_english_first_cap;

        internal T3(string _name_english_first_cap, string _name_cryptic_first_cap, T1[] _t1s)
        {
            this._name_english_first_cap = _name_english_first_cap;
            elems.Add(
                _name_english_first_cap,
                new Elem(_name_english_first_cap, _name_cryptic_first_cap, _tn, _t1s));
        }

        public Elem Elem => elems[_name_english_first_cap];
    }

    private static readonly T3
        stone = new("Stone", "Lapis", New_T1s(earth,earth,earth));

    // T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4
    // Tier 4 Elements section

    public readonly struct T4
    {
        private const int _tn = 4;

        private readonly string _name_english_first_cap;

        internal T4(string _name_english_first_cap, string _name_cryptic_first_cap, T1[] _t1s)
        {
            this._name_english_first_cap = _name_english_first_cap;
            elems.Add(
                _name_english_first_cap,
                new Elem(_name_english_first_cap, _name_cryptic_first_cap, _tn, _t1s));
        }

        public Elem Elem => elems[_name_english_first_cap];
    }

    private static readonly T4
        vvoid = new("Void", "Aether", New_T1s(fire,earth,water,air));

}

