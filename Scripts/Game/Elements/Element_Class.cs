using System;
using System.Collections.Generic;

namespace elemio;

internal static partial class Element_Structs {
    internal sealed class Element : IEquatable<Element> {
        internal int TN { get; }
        internal IReadOnlyList<T1> T1s { get; }
        internal ElementType? Element_Type =>
            TN == 1 ? T1s[0].Element_Type : null;

        private readonly string _Name_English_First_Cap;
        private readonly string _Name_Cryptic_First_Cap;

        public Element(
            string __Name_English_First_Cap,
            string __Name_Cryptic_First_Cap,
            int tn_expected,
            T1[] __T1s) {

            ArgumentNullException.ThrowIfNull(__T1s);

            _Name_English_First_Cap = __Name_English_First_Cap;
            _Name_Cryptic_First_Cap = __Name_Cryptic_First_Cap;
            T1s = Array.AsReadOnly([.. __T1s]);
            TN = T1s.Count;

            if (TN != tn_expected)
                throw new Exception($"{tn_expected} '__T1s' expected; {TN} received.");
        }

        internal string Name_English => _Name_English_First_Cap;
        internal string Name_Cryptic => _Name_Cryptic_First_Cap;
        internal string Name_Cryptic_Stylized =>
            _Name_Cryptic_First_Cap.ToUpper().Replace('u', 'v').Replace('U', 'V');

        public bool Equals(Element other) =>
            other is not null && Name_English == other.Name_English;

        public override bool Equals(object obj) =>
            obj is Element other && Equals(other);

        public override int GetHashCode() =>
            StringComparer.Ordinal.GetHashCode(Name_English);

        internal float CalcCounterMultAgainst(Element against) {
            ArgumentNullException.ThrowIfNull(against);

            static bool ThisCountersThat(T1 this_t1, T1 that_t1) {
                foreach (T1Counter t1_counter in T1Counters) {
                    if (
                        t1_counter.Counterer.Element_Type == this_t1.Element_Type
                        && t1_counter.Countered.Element_Type == that_t1.Element_Type
                    )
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
