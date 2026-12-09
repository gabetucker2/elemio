namespace elemio;

internal static class Map_Client {
    internal static void Update() {
        Mouse_Gridline_Renderer.Render();
        Route_Draw.Draw();
        Icon_Draw.Draw();
    }
}
