using System;

namespace elemio {
    public class Data_Static_Elems {
        
        public struct T1_Elem(string _name_English_FirstCap, string _name_Cryptic_FirstCap)
        {
            public string name_English {
                get => name_Cryptic_FirstCap;
                set => _name_English_FirstCap;
            }
            private string name_Cryptic_FirstCap;

            public string name_Cryptic {
                get => name_Cryptic_Stylized;
                set {
                    name_Cryptic_FirstCap = _name_Cryptic_FirstCap;
                    name_Cryptic_Stylized =
                        _name_Cryptic_FirstCap.ToUpper().Replace('u', 'v').Replace('U', 'V');
                }
            }
            private string name_Cryptic_FirstCap;
            private string name_Cryptic_Stylized;
        }

        public T1_Elem[] T1_Elems = [
            new T1_Elem("Fire", "Ignis"),
            new T1_Elem("Earth", "Terra"),
            new T1_Elem("Air", "Aer"),
            new T1_Elem("Water", "Aqua"),
        ];

    }
}
