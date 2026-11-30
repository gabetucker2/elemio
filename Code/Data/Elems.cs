using System.Reflection.Metadata.Ecma335;

namespace elemio
{
    public class Data_Elems
    {

        // Meta
        public Dictionary <string,Elem> elems = []; // key: string name_English ; val: Elem elem

        public static struct Elem(string _name_English_FirstCap, string _name_Cryptic_FirstCap)
        {
            // Naming stuff
            public string Name_English
            {
                readonly get => name_Cryptic_FirstCap;
                readonly set => _name_English_FirstCap;
            }
            private readonly string name_Cryptic_FirstCap;

            public string Name_Cryptic
            {
                readonly get => name_Cryptic_Stylized;
                set
                {
                    name_Cryptic_FirstCap = _name_Cryptic_FirstCap;
                    name_Cryptic_Stylized =
                        _name_Cryptic_FirstCap.ToUpper().Replace('u', 'v').Replace('U', 'V');
                }
            }
            private readonly string name_Cryptic_FirstCap;
            private string name_Cryptic_Stylized;
            
            // Conversions
            public static T1_Elem[] ToT1s()
            {
                if (this is T1_Elem)
                {
                    return new T1_Elem[](this);
                } // !!! Add for T2, T3, and T4
                else
                {
                    throw new InvalidOperationException("Non-element argument passed into function.");
                }
            }
        }

        // T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1 ~ T1
        // Tier 1 Elements section

        public static struct T1_Elem(string _name_English_FirstCap, string _name_Cryptic_FirstCap)
        {
            public Elem Elem
            {
                get => elems[Elem.name_English];
                set => elems[Elem.name_English] = new Elem(_name_English_FirstCap, _name_Cryptic_FirstCap);
            }
        }

        public static T1_Elem
            fire = new("Fire", "Ignis"),
            earth = new("Earth", "Terra"),
            air = new("Air", "Aer"),
            water = new("Water", "Aqua");

        public static float t1_Counter_Mult = 0.8f;
        public static struct T1_Counter(T1_Elem _counterer, T1_Elem _countered)
        {
            public T1_Elem Counterer
            {
                get;
                readonly set => _counterer;
            }
            public T1_Elem Countered
            {
                get;
                readonly set => _countered;
            }
        }

        public static T1_Counter[] t1_Counters = [
            new(Fire, Earth),
            new(Earth, Air),
            new(Air, Water),
            new(Water, Fire)
        ];

        // T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2 ~ T2
        // Tier 2 Elements section


    }
}
