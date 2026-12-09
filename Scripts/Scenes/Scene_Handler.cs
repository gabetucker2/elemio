using System;
using System.Collections.Generic;

using static elemio.Scene_Structs;

namespace elemio;

internal static class Scene_Handler {
    private static Dictionary<string, Scene> _Scenes;
    private static Scene? _Active_Scene;
    private static bool _Initialized;

    internal static IReadOnlyDictionary<string, Scene> Scenes {
        get {
            if (!_Initialized)
                throw new InvalidOperationException(
                    "Scene_Handler must be initialized before access."
                );

            return _Scenes;
        }
    }

    internal static Scene Active_Scene {
        get {
            if (!_Initialized)
                throw new InvalidOperationException(
                    "Scene_Handler must be initialized before accessing the active scene."
                );

            if (!_Active_Scene.HasValue)
                throw new InvalidOperationException(
                    "An active scene must be selected before access."
                );

            return _Active_Scene.Value;
        }
    }

    internal static void Initialize(IEnumerable<Scene> scenes) {
        ArgumentNullException.ThrowIfNull(scenes);

        if (_Initialized)
            throw new InvalidOperationException(
                "Scene_Handler cannot be initialized more than once."
            );

        Dictionary<string, Scene> scenes_by_name = new(
            StringComparer.Ordinal
        );

        foreach (Scene scene in scenes) {
            if (string.IsNullOrWhiteSpace(scene.Name))
                throw new InvalidOperationException(
                    "Scenes must have a non-empty name."
                );

            if (!scenes_by_name.TryAdd(scene.Name, scene))
                throw new InvalidOperationException(
                    $"Duplicate scene name: {scene.Name}"
                );
        }

        _Scenes = scenes_by_name;
        _Initialized = true;
    }

    internal static Scene GetScene(string name) {
        if (!_Initialized)
            throw new InvalidOperationException(
                "Scene_Handler must be initialized before retrieving scenes."
            );

        if (!_Scenes.TryGetValue(name, out Scene scene))
            throw new KeyNotFoundException(
                $"Scene is not registered: {name}"
            );

        return scene;
    }

    internal static void SelectScene(string name) {
        _Active_Scene = GetScene(name);
    }

    internal static void Uninitialize() {
        if (!_Initialized)
            throw new InvalidOperationException(
                "Scene_Handler cannot be uninitialized before initialization."
            );

        _Scenes.Clear();
        _Scenes = null;
        _Active_Scene = null;
        _Initialized = false;
    }
}
