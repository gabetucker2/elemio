namespace elemio;

internal static partial class Icon_Structs {
    internal readonly struct IconPackData {

        internal readonly string Name;
        internal readonly IconData
            Village,
            Checkpoint,
            City,
            Caravan,
            Caravan_Animate_1,
            Caravan_Animate_2;

        public IconPackData(
            string name,
            IconData village,
            IconData checkpoint,
            IconData city,
            IconData caravan,
            IconData caravan_animate_1,
            IconData caravan_animate_2) {

            Name = name;
            Village = village;
            Checkpoint = checkpoint;
            City = city;
            Caravan = caravan;
            Caravan_Animate_1 = caravan_animate_1;
            Caravan_Animate_2 = caravan_animate_2;
        }
    }
}
