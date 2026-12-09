using System;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

internal static class ShapeObject_Handler {
    private static GraphicsDevice _Graphics_Device;
    internal static GraphicsDevice Graphics_Device {
        get {
            ArgumentNullException.ThrowIfNull(_Graphics_Device);
            return _Graphics_Device;
        }
    }

    private static SpriteBatch _Sprite_Batch;
    internal static SpriteBatch Sprite_Batch {
        get {
            if (_Sprite_Batch is null || _Sprite_Batch.IsDisposed) {
                throw new InvalidOperationException(
                    "ShapeObject_Handler.Initialize must run before drawing shape objects."
                );
            }

            return _Sprite_Batch;
        }
    }

    internal static void Initialize(GraphicsDevice graphics_device) {
        ArgumentNullException.ThrowIfNull(graphics_device);

        Dispose();
        _Graphics_Device = graphics_device;
        _Sprite_Batch = new SpriteBatch(Graphics_Device);
    }

    internal static void Dispose() {
        _Sprite_Batch?.Dispose();
        _Sprite_Batch = null;
        _Graphics_Device = null;
    }
}
