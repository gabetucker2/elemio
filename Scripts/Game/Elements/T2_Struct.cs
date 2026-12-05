namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct T2 {
        private const int _TN = 2;

        private readonly string _Name_English_First_Cap;

        public T2(string __Name_English_First_Cap, string __name_cryptic_first_cap, T1[] __t1s) {
            this._Name_English_First_Cap = __Name_English_First_Cap;
            elems.Add(
                __Name_English_First_Cap,
                new Element(__Name_English_First_Cap, __name_cryptic_first_cap, _TN, __t1s));
        }

        internal Element Element => elems[_Name_English_First_Cap];
    }
}
