using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace elemio;

// !!! Needs additional human review

internal class Game1 : Game {
    private GraphicsDeviceManager _graphics;

    public Game1() {
        _graphics = new GraphicsDeviceManager(this);
        IsFixedTimeStep = false;
        _graphics.SynchronizeWithVerticalRetrace = true;
        ConfigureWindow();
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    private void ConfigureWindow() {
        Window.AllowUserResizing = true;

        _graphics.IsFullScreen = false; // Legacy fullscreen
        _graphics.HardwareModeSwitch = false; // More seamless transition between borderless and bordered

        Window.IsBorderless = Client_Settings.fullscreen_mode; // Fullscreen bordered

        if (Client_Settings.fullscreen_mode) {
            DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            Window.Position = Point.Zero;
            _graphics.PreferredBackBufferWidth = display.Width;
            _graphics.PreferredBackBufferHeight = display.Height;
        }
    }

    protected override void Initialize() {
        base.Initialize();
    }

    protected override void LoadContent() {
        Content_Handler.Initialize(Content);
        Element_Initializer.Initialize();
        IconPack_Initializer.Initialize();
        Teams_Initializer.Initialize();
        Building_Initializer.Initialize();
        Shape_Handler.Initialize(GraphicsDevice);
        Prebake_Handler.Initialize();
        Camera_Handler.Initialize(Window);

        // TODO: use this.Content to load your game content here
    }

    protected override void UnloadContent() {
        Camera_Handler.Uninitialize(Window);
        Prebake_Handler.Dispose();
        Shape_Handler.Dispose();
        Map_Focus.Reset();
        Building_Initializer.Uninitialize();
        Teams_Initializer.Uninitialize();
        IconPack_Initializer.Uninitialize();
        Element_Initializer.Uninitialize();
        Content_Handler.Uninitialize(Content);
        base.UnloadContent();
    }

    protected override void Update(GameTime game_time) {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        Camera_Zoom.Update();
        Mouse_Pan_Camera.Update();
        Map_Focus.Update();
        Icon_Draw.Update((float)game_time.ElapsedGameTime.TotalSeconds);

        base.Update(game_time);
    }

    protected override void Draw(GameTime game_time) {
        GraphicsDevice.Clear(Client_Settings.Color_Background);

        Shape_Handler.Sprite_Batch.Begin();
        Map_Client.Update();
        Shape_Handler.Sprite_Batch.End();

        // TODO: Add your drawing code here

        base.Draw(game_time);
    }
}
