namespace elemio;

internal static class Prebake_Handler {

    internal static void Initialize() {
        Dispose();
        Pixel_Prebake.Initialize();
        Gridline_X_Prebake.PrebakeDefault();
    }

    internal static void Dispose() {
        Gridline_X_Prebake.Dispose();
        Circle_Prebake.Dispose();
        Pixel_Prebake.Dispose();
    }
}
