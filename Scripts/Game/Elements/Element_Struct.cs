using System;

namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct Element {
        internal readonly int TN;
        internal readonly T1[] T1s;

        private readonly string _Name_English_First_Cap;
        private readonly string _Name_Cryptic_First_Cap;

        public Element(string __Name_English_First_Cap, string __Name_Cryptic_First_Cap, int tn_expected, T1[] __T1s) {
            this._Name_English_First_Cap = __Name_English_First_Cap;
            this._Name_Cryptic_First_Cap = __Name_Cryptic_First_Cap;

            T1s = __T1s;
            TN = T1s.Length;

            if (TN != tn_expected)
                throw new Exception($"{tn_expected} '__T1s' expected; {TN} received.");
        }

        internal string Name_English => _Name_English_First_Cap;
        internal string Name_Cryptic => _Name_Cryptic_First_Cap;
        internal string Name_Cryptic_Stylized => _Name_Cryptic_First_Cap.ToUpper().Replace('u', 'v').Replace('U', 'V');

        internal bool Equals(Element other) => Name_English == other.Name_English;

        internal float CalcCounterMultAgainst(Element against) {
            static bool ThisCountersThat(T1 this_t1, T1 that_t1) {
                foreach (T1Counter t1_counter in T1Counters) {
                    if (t1_counter.Counterer.Element.Equals(this_t1) && t1_counter.Countered.Element.Equals(that_t1))
                        return true;
                }
                return false;
            }

            float working_mult = 1f;
            foreach (T1 this_t1 in T1s) {
                foreach (T1 that_t1 in against.T1s) {
                    if (ThisCountersThat(this_t1, that_t1))
                        working_mult += Server_Settings.counter_mult_offset_per_t1;
                    else if (ThisCountersThat(that_t1, this_t1))
                        working_mult -= Server_Settings.counter_mult_offset_per_t1;
                }
            }

            return working_mult;
        }
    }
}
