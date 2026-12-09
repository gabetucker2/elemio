using System;

namespace elemio;

internal static partial class Element_Structs {
    internal readonly struct ElementResource {
        internal readonly ElementType Element_Type;
        internal readonly int N_Resources;

        internal ElementResource(ElementType __Element_Type, int __N_Resources) {
            ArgumentOutOfRangeException.ThrowIfNegative(__N_Resources);

            Element_Type = __Element_Type;
            N_Resources = __N_Resources;
        }
    }
}
