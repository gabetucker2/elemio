using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace elemio;

internal static class Pixel_Prebake {

    private static Texture2D _Texture;

    internal static Texture2D Texture {
        get {
            if (_Texture is null || _Texture.IsDisposed)
                throw new InvalidOperationException(
                    "Prebake_Handler.Initialize must run before drawing shapes."
                );

            return _Texture;
        }
    }

    internal static void Initialize() {
        Dispose();

        _Texture = new Texture2D(
            ShapeObject_Handler.Graphics_Device,
            1,
            1
        );
        _Texture.SetData([Color.White]);
    }

    internal static void Dispose() {
        _Texture?.Dispose();
        _Texture = null;
    }
}
