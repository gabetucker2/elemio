using static elemio.Element_Structs;

namespace elemio;

internal static class Element_Initializer {

    internal static void Initialize() {

        // Manually add below ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        T1 fire = new("Fire", "Ignis");
        T1 earth = new("Earth", "Terra");
        T1 air = new("Air", "Aer");
        T1 water = new("Water", "Aqua");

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
