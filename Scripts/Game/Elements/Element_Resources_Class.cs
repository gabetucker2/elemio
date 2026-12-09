namespace elemio;

internal static partial class Element_Structs {
    internal sealed class ElementResources {

        internal ElementResource Fire { get; private set; }
        internal ElementResource Water { get; private set; }
        internal ElementResource Earth { get; private set; }
        internal ElementResource Air { get; private set; }

        internal ElementResources(
            int fire = 0,
            int water = 0,
            int earth = 0,
            int air = 0) {

            Fire = new(ElementType.Fire, fire);
            Water = new(ElementType.Water, water);
            Earth = new(ElementType.Earth, earth);
            Air = new(ElementType.Air, air);
        }
    }
}
