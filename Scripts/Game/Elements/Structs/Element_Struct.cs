using System;

namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct Element {
        internal readonly int TN;
        internal readonly T1[] T1s;

        private readonly string _Name_English_First_Cap;
        private readonly string _Name_Cryptic_First_Cap;

        internal Element(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap, int _TN, T1[] _T1s) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            this._Name_Cryptic_First_Cap = _Name_Cryptic_First_Cap;

            T1s = _T1s;
            TN = T1s.Length;

            if (TN != _TN)
                throw new Exception($"{_TN} '_T1s' expected; {TN} received.");
        }

        internal string Name_English => _Name_English_First_Cap;
        internal string Name_Cryptic => _Name_Cryptic_First_Cap;
        internal string Name_Cryptic_Stylized => _Name_Cryptic_First_Cap.ToUpper().Replace('u', 'v').Replace('U', 'V');

        internal bool Equals(Element other) {
            return Name_English == other.Name_English;
        }

        internal float Calc_Counter_Mult_Against(Element _against) {
            static bool This_Counters_That(T1 _this_t1, T1 _that_t1) {
                foreach (T1Counter _T1Counter in T1Counters) {
                    if (_T1Counter.Counterer.Element.Equals(_this_t1) && _T1Counter.Countered.Element.Equals(_that_t1))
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
}
