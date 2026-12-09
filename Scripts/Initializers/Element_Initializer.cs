using Microsoft.Xna.Framework;

using static elemio.Element_Structs;

namespace elemio;

internal static class Element_Initializer {

    internal static void Initialize() {

        // Manually add below ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        T1 fire = new(
            ElementType.Fire,
            new Color(255, 90, 35),
            "Fire",
            "Ignis"
        );
        T1 earth = new(
            ElementType.Earth,
            new Color(110, 80, 45),
            "Earth",
            "Terra"
        );
        T1 air = new(
            ElementType.Air,
            new Color(190, 230, 255),
            "Air",
            "Aer"
        );
        T1 water = new(
            ElementType.Water,
            new Color(35, 120, 255),
            "Water",
            "Aqua"
        );

        Element_Structs.Initialize(
            [fire, earth, air, water],
            [
                (fire, earth),
                (earth, air),
                (air, water),
                (water, fire)
            ]
        );

        _ = new T2("Oil", "Oleum", NewT1s(earth, water));
        _ = new T3("Stone", "Lapis", NewT1s(earth, earth, earth));
        _ = new T4("Void", "Aether", NewT1s(fire, earth, water, air));
    }

    internal static void Uninitialize() =>
        Element_Structs.Uninitialize();
}
