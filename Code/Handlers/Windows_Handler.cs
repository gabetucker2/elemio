using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

public static class Windows_Handler
{
    public static void Configure(Game game, GraphicsDeviceManager graphics)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(graphics);

        game.Window.AllowUserResizing = true;

        graphics.IsFullScreen = false; // Legacy fullscreen
        graphics.HardwareModeSwitch = false; // More seamless transition between borderless and bordered

        game.Window.IsBorderless = Client_Settings.fullscreen_mode; // Fullscreen bordered

        if (Client_Settings.fullscreen_mode)
        {
            DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            game.Window.Position = Point.Zero;
            graphics.PreferredBackBufferWidth = display.Width;
            graphics.PreferredBackBufferHeight = display.Height;
        }
    }
}
