using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

internal static class Window_Handler {
    internal static void Configure(Game game, GraphicsDeviceManager graphics) {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(graphics);

        GameWindow game_window = game.Window;

        game_window.AllowUserResizing = true;

        graphics.IsFullScreen = false; // Legacy fullscreen
        graphics.HardwareModeSwitch = false; // More seamless transition between borderless and bordered

        game_window.IsBorderless = Client_Settings.fullscreen_mode; // Fullscreen bordered

        if (Client_Settings.fullscreen_mode) {
            DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            game_window.Position = Point.Zero;
            graphics.PreferredBackBufferWidth = display.Width;
            graphics.PreferredBackBufferHeight = display.Height;
        }
    }
}
