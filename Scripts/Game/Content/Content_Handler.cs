using Microsoft.Xna.Framework.Content;
using System;

namespace elemio;

internal static class Content_Handler {

    // !!! review

    private static ContentManager _Main_Content;
    private static bool _Main_Content_Initialized;

    internal static ContentManager Main_Content {
        get {
            if (!_Main_Content_Initialized)
                throw new InvalidOperationException(
                    "Content_Handler must be initialized before loading content."
                );

            return _Main_Content;
        }
    }

    internal static void Initialize(ContentManager content) {
        ArgumentNullException.ThrowIfNull(content);

        if (_Main_Content_Initialized)
            throw new InvalidOperationException(
                "Content_Handler cannot be initialized more than once."
            );

        _Main_Content = content;
        _Main_Content_Initialized = true;
    }

    internal static void Uninitialize(ContentManager content) {
        ArgumentNullException.ThrowIfNull(content);

        if (!_Main_Content_Initialized)
            throw new InvalidOperationException(
                "Content_Handler cannot be uninitialized before initialization."
            );

        if (!ReferenceEquals(_Main_Content, content))
            throw new InvalidOperationException(
                "Content_Handler must be uninitialized using its original ContentManager."
            );

        _Main_Content = null;
        _Main_Content_Initialized = false;
    }
}
