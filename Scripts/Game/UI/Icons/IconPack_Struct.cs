using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;

using static elemio.Team_Structs;

namespace elemio;

internal static partial class Icon_Structs {
    internal struct IconPack {

        internal readonly string Name;
        internal readonly Team Team;
        internal readonly Icon
            Village,
            Checkpoint,
            City;

        public IconPack(
            string __Name,
            Team __Team,
            string icon_pack_name,
            Vector2 __Village_Offset,
            Vector2 __Checkpoint_Offset,
            Vector2 __City_Offset) {

            Name = __Name;
            Team = __Team;

            string folder = icon_pack_name
                .TrimEnd('/', '\\')
                .Replace('\\', '/');
            var content = Content_Handler.Main_Content;

            string folder_path = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    content.RootDirectory,
                    folder
                )
            );

            if (!Directory.Exists(folder_path))
                throw new DirectoryNotFoundException(
                    $"Icon pack folder does not exist: {folder_path}"
                );

            Village = new(
                content.Load<Texture2D>($"{folder}/Village"),
                __Village_Offset,
                __Team.Color
            );

            Checkpoint = new(
                content.Load<Texture2D>($"{folder}/Checkpoint"),
                __Checkpoint_Offset,
                __Team.Color
            );

            City = new(
                content.Load<Texture2D>($"{folder}/City"),
                __City_Offset,
                __Team.Color
            );

        }

    }
}
