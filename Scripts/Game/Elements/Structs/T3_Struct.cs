namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct T3 {
        private const int _TN = 3;

        private readonly string _Name_English_First_Cap;

        public T3(string __Name_English_First_Cap, string __Name_Cryptic_First_Cap, T1[] __T1s) {
            this._Name_English_First_Cap = __Name_English_First_Cap;
            elems.Add(
                __Name_English_First_Cap,
                new Element(__Name_English_First_Cap, __Name_Cryptic_First_Cap, _TN, __T1s));
        }

        internal Element Element => elems[_Name_English_First_Cap];
    }
}
