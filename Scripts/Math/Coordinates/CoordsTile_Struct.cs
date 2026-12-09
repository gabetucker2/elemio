using Microsoft.Xna.Framework;
using System;

namespace elemio;

internal static partial class Coord_Structs {
    internal struct CoordsTile {

        internal int X { get; private set; }
        internal int Y { get; private set; }

        internal bool Enabled =>
            Mouse_Gridline_Renderer.IsTileEnabled(this);

        internal static float GetRowXOffset(int y) =>
            y % 2 != 0 ? 0.5f : 0f;

        private Vector2? _Variance_Offset;
        internal Vector2 Variance_Offset {
            get {
                _Variance_Offset ??= GetVarianceOffset(X, Y);
                return _Variance_Offset.Value;
            }
        }

        private Coords2? _Coords2;
        internal Coords2 Coords2 {
            get {
                _Coords2 ??= new(
                    (
                        X
                        + GetRowXOffset(Y)
                        + Variance_Offset.X
                    ) * Server_Settings.gridline_point_spacing,
                    (
                        Y
                        + Variance_Offset.Y
                    ) * Server_Settings.gridline_point_spacing,
                    CoordSpace.GlobalSpace
                );
                return _Coords2.Value;
            }
        }

        public CoordsTile(int __X, int __Y) {
            X = __X;
            Y = __Y;
        }

        private static Vector2 GetVarianceOffset(int x, int y) {
            float variance_radius = Server_Settings.building_variance_radius;
            ArgumentOutOfRangeException.ThrowIfLessThan(variance_radius, 0f);

            uint coordinate_hash = GetCoordinateHash(x, y);
            float angle = coordinate_hash
                / ((float)uint.MaxValue + 1f)
                * MathF.PI
                * 2f;

            return new Vector2(
                MathF.Cos(angle),
                MathF.Sin(angle)
            ) * variance_radius;
        }

        private static uint GetCoordinateHash(int x, int y) {
            unchecked {
                uint hash =
                    (uint)x * 0x8DA6B343u
                    ^ (uint)y * 0xD8163841u
                    ^ 0x9E3779B9u;

                hash ^= hash >> 16;
                hash *= 0x7FEB352Du;
                hash ^= hash >> 15;
                hash *= 0x846CA68Bu;
                hash ^= hash >> 16;

                return hash;
            }
        }

    }
}
