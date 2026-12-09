using Microsoft.Xna.Framework;

namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct T1 {
        private const int _TN = 1;

        private readonly string _Name_English_First_Cap;
        internal ElementType Element_Type { get; }
        internal Color Color { get; }

        public T1(
            ElementType __Element_Type,
            Color __Color,
            string __Name_English_First_Cap,
            string __Name_Cryptic_First_Cap) {

            Element_Type = __Element_Type;
            Color = __Color;
            _Name_English_First_Cap = __Name_English_First_Cap;

            T1[] t1s = [this];
            elems.Add(
                __Name_English_First_Cap,
                new Element(__Name_English_First_Cap, __Name_Cryptic_First_Cap, _TN, t1s));
        }

        internal Element Element => elems[_Name_English_First_Cap];
    }
}
