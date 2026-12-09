using static elemio.Team_Structs;

namespace elemio;

internal static class Building_Initializer {

    internal static void Initialize() {

        // Manually add below ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        Building[] buildings = [
             new Village(new(0, 0), Teams_Initializer.Green_Team),
             new City(new(1, 0), Teams_Initializer.Green_Team),
             new Checkpoint(new(-2, 2), Teams_Initializer.Agnostic_Team)
        ];

        Building_Handler.Initialize(buildings);
    }

    internal static void Uninitialize() =>
        Building_Handler.Uninitialize();

}
