namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct T1 {
        private const int _TN = 1;

        private readonly string _Name_English_First_Cap;
        private readonly string _Name_Cryptic_First_Cap;

        public T1(string __Name_English_First_Cap, string __Name_Cryptic_First_Cap) {
            this._Name_English_First_Cap = __Name_English_First_Cap;
            this._Name_Cryptic_First_Cap = __Name_Cryptic_First_Cap;

            T1[] t1s = [this];
            elems.Add(
                __Name_English_First_Cap,
                new Element(__Name_English_First_Cap, __Name_Cryptic_First_Cap, _TN, t1s));
        }

        internal Element Element => elems[_Name_English_First_Cap];
    }
}
