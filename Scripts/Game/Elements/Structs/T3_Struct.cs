namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct T3 {
        private const int _TN = 3;

        private readonly string _Name_English_First_Cap;

        internal T3(string _Name_English_First_Cap, string _Name_Cryptic_First_Cap, T1[] _T1s) {
            this._Name_English_First_Cap = _Name_English_First_Cap;
            elems.Add(
                _Name_English_First_Cap,
                new Element(_Name_English_First_Cap, _Name_Cryptic_First_Cap, _TN, _T1s));
        }

        internal Element Element => elems[_Name_English_First_Cap];
    }
}
