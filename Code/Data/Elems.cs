using System.Linq;

namespace elemio
{
    public class Data_Elems
    {

        // Elem meta
        public Dictionary <string,Elem> elems = []; // key: string Name_English ; val: Elem elem

        public static struct Elem(string _name_English_FirstCap, string _name_Cryptic_FirstCap, int _tn, T1[] _t1s)
        {
            // Naming stuff
            public string Name_English
            {
                readonly get => name_Cryptic_FirstCap;
                readonly set => _name_English_FirstCap;
            }
            private readonly string name_Cryptic_FirstCap;

            public string Name_Cryptic
            {
                readonly get => name_Cryptic_Stylized;
                set
                {
                    name_Cryptic_FirstCap = _name_Cryptic_FirstCap;
                    name_Cryptic_Stylized =
                        _name_Cryptic_FirstCap.ToUpper().Replace('u','v').Replace('U','V');
                }
            }
            private readonly string name_Cryptic_FirstCap;
            private string name_Cryptic_Stylized;

            // TN
            public int TN
            {
                get;
                set
                {
                    if (_t1s.Length != _tn) // Crash program if incorrect amount of T1s entered into T2/T3/T4
                    {
                        throw new Exception($"{_tn} '_t1s' expected; {_t1s.Length} received.");
                    }
                    this = _t1s.Length;
                }
            }

            // T1 storage
            private T1[] t1s = null;
            public static T1[] T1s
            {
                get;
                set
                {
                    if (_tn != _t1s)
                    {
                        throw new Exception($"_tn ({_tn}) != _t1s.Length ({_t1s.Length}).");
                    }
                    this = _t1s;
                }
            }

            public float Calc_Counter_Mult_Against(Elem _against) // Return a multiplier to account for this element against that element
            {
                static bool This_Counters_That(T1 _this_T1, T1 _that_T1)
                {
                    foreach (T1_Counter _t1_counter in t1_Counters)
                    {
                        if (_t1_counter.Counterer == _this_T1 && _t1_counter.Countered == _that_T1)
                        {
                            return true;
                        }
                    }
                    return false;
                }

                float _working_mult = 1f;
                foreach (T1 _this_T1 in T1s)
                {
                    foreach (T1 _that_T1 in _against.T1s)
                    {
                        if (This_Counters_That(_this_T1, _that_T1))
                        {
                            _working_mult += counter_Mult_Offset_Per_T1;
                        }
                        else if (This_Counters_That(_that_T1, _this_T1))
                        {
                            _working_mult -= counter_Mult_Offset_Per_T1;
                        }
                    }
                }

                return _working_mult;
            }
        }

        // T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1
        // Tier 1 Elements section

        public static struct T1(string _name_English_FirstCap, string _name_Cryptic_FirstCap, T1[] _t1s)
        {
            private const int _tn = 1;
            public Elem Elem
            {
                get => elems[Elem.name_English];
                set => elems[Elem.name_English] = new Elem(_name_English_FirstCap, _name_Cryptic_FirstCap, _tn, _t1s);
            }
        }

        private static struct T1_Counter(T1 _counterer, T1 _countered)
        {
            public T1 Counterer
            {
                get;
                readonly set => _counterer;
            }
            public T1 Countered
            {
                get;
                readonly set => _countered;
            }
        }

        public static T1[] New_T1s(T1 _t1_1, T1 _t1_2 = null, T1 _t1_3 = null, T1 _t1_4 = null)
        {
            T1[] _working_t1s = [_t1_1];
            if (_t1_2 != null)
            {
                _working_t1s = _working_t1s.Append(_t1_2);
            }
            if (_t1_3 != null)
            {
                _working_t1s = _working_t1s.Append(_t1_3);
            }
            if (_t1_4 != null)
            {
                _working_t1s = _working_t1s.Append(_t1_4);
            }
            t1_order = [.. t1_order.OrderBy(_v => Array.IndexOf(t1_order, _v))]; // Sort into fire / earth / air / water uniform order
            return _working_t1s;
        }

        private const T1
            fire = new("Fire", "Ignis"),
            earth = new("Earth", "Terra"),
            air = new("Air", "Aer"),
            water = new("Water", "Aqua");
        private const T1[] t1_order = [fire, earth, air, water];
        public const float counter_Mult_Offset_Per_T1 = 0.1f;
        public const T1_Counter[] t1_Counters = [
            new(fire, earth),
            new(earth, air),
            new(air, water),
            new(water, fire)
        ];

        // T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2
        // Tier 2 Elements section

        public static struct T2(string _name_English_FirstCap, string _name_Cryptic_FirstCap, T1[] _t1s)
        {
            private const int _tn = 2;
            public Elem Elem
            {
                get => elems[Elem.name_English];
                set {
                    this = new Elem(_name_English_FirstCap, _name_Cryptic_FirstCap, _tn, _t1s);
                    T1s = _t1s;
                }
            }
        }

        private const T2
            oil = new("Oil", "Oleum", New_T1s(earth,water));

        // T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3 ~ T3
        // Tier 3 Elements section

        public static struct T3(string _name_English_FirstCap, string _name_Cryptic_FirstCap, T1[] _t1s)
        {
            private const int _tn = 3;
            public Elem Elem
            {
                get => elems[Elem.name_English];
                set {
                    this = new Elem(_name_English_FirstCap, _name_Cryptic_FirstCap, _tn, _t1s);
                    T1s = _t1s;
                }
            }
        }

        private const T3
            stone = new("Stone", "Lapis", New_T1s(earth,earth,earth));

        // T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4 ~ T4
        // Tier 4 Elements section

        public static struct T4(string _name_English_FirstCap, string _name_Cryptic_FirstCap, T1[] _t1s)
        {
            private const int _tn = 4;
            public Elem Elem
            {
                get => elems[Elem.name_English];
                set {
                    this = new Elem(_name_English_FirstCap, _name_Cryptic_FirstCap, _tn, _t1s);
                    T1s = _t1s;
                }
            }
        }

        private const T4
            vvoid = new("Void", "Aether", New_T1s(fire,earth,water,air));

    }
}
