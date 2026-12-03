namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct T2 {
        private const int _TN = 2;

        private readonly string _Name_English_First_Cap;

        internal T2(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap, T1[] _T1s) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            elems.Add(
                _Name_English_First_Cap,
                new Element(_Name_English_First_Cap, _Name_Cryptic_First_Cap, _TN, _T1s));
        }

        internal Element Element => elems[_Name_English_First_Cap];
    }
}
