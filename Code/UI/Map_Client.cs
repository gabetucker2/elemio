using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

public static class Map_Client
{
    // !!! review all below, AI wrote all of it

    private static GraphicsDevice _graphics_Device;
    private static Texture2D _originLineTexture; // !!! needs to be centralized with all textures

    public static void Initialize(GraphicsDevice graphics_Device)
    {
        ArgumentNullException.ThrowIfNull(graphics_Device);

        _graphics_Device = graphics_Device;
    }

    public static void Update()
    {
        if (_graphics_Device is null)
            throw new InvalidOperationException("Map_Client.Initialize must run before Map_Client.Update.");

        _originLineTexture?.Dispose();
        _originLineTexture = new Texture2D(_graphics_Device, 1, 1);
        _originLineTexture.SetData([Client_Settings.map_gridline_color]);
    }

    public static void Draw(SpriteBatch sprite_Batch)
    {
        ArgumentNullException.ThrowIfNull(sprite_Batch);

        if (_originLineTexture is null)
            throw new InvalidOperationException("Map_Client.Update must run before Map_Client.Draw.");

        Vector2 origin = Map_Client_Data.map_client_origin;
        Rectangle destination = new(
            (int)origin.X,
            (int)origin.Y,
            Client_Settings.map_gridline_length,
            Client_Settings.map_gridline_thickness
        );

        sprite_Batch.Draw(_originLineTexture, destination, Color.White);
    }

    public static void Dispose()
    {
        _originLineTexture?.Dispose();
        _originLineTexture = null;
        _graphics_Device = null;
    }
}
