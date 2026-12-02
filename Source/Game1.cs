using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace elemio;

// !!! Needs additional human review

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _sprite_batch;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Window_Handler.Configure(this, _graphics);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _sprite_batch = new SpriteBatch(GraphicsDevice);
        Map_Client.Initialize(GraphicsDevice);
        Window.Initialize();

        // TODO: use this.Content to load your game content here
    }

    protected override void UnloadContent()
    {
        Window.Uninitialize();
        Map_Client.Dispose();
        base.UnloadContent();
    }

    protected override void Update(GameTime game_time)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        // TODO: Add your update logic here

        base.Update(game_time);
    }

    protected override void Draw(GameTime game_time)
    {
        GraphicsDevice.Clear(Client_Settings.Background_Color);

        _sprite_batch.Begin();
        Map_Client.Draw(_sprite_batch);
        _sprite_batch.End();

        // TODO: Add your drawing code here

        base.Draw(game_time);
    }
}
