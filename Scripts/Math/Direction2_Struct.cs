using System;
using Microsoft.Xna.Framework;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;

namespace elemio;

internal static partial class Direction_Struct {
    internal struct Direction2 {

        // <-A,B-> is a unit delta vector in the unit circle
        private Vector2? _A;
        internal Vector2 A {
            get {
                _A ??= Vector2.Zero;
                return _A.Value;
            }
        }
        internal Vector2 Anchor => A;

        internal Vector2 B { get; private set; }
        internal readonly Vector2 Delta => B;

        internal float Rads { get; private set; }
        internal readonly float Theta => Rads;

        internal float Degs { get; private set; }

        public Direction2()
            : this(
                Server_Settings.Default_Direction_V2.X,
                Server_Settings.Default_Direction_V2.Y
            ) { }

        public Direction2(Vector2 v2)
            : this(v2.X, v2.Y) { }

        public Direction2(Vector2Line v2l)
            : this(v2l.Delta.X, v2l.Delta.Y) { }

        // (x,y) on unit circle = (cos(theta), sin(theta))
        //   => sin(theta) / cos(theta) = y/x
        //   => tan(theta) = y/x
        //   => arctan(tan(theta)) = arctan(y/x)
        //   => arctan(y/x) = theta
        // But this fails when x == 0 and when calculating signs for x and y, so instead use:
        //   => arctan2(y/x) = theta
        public Direction2(float x, float y)
            : this(MathF.Atan2(y, x), AngleType.Radian) { }

        public Direction2(
            float rads_or_degs,
            AngleType angle_type = AngleType.Radian) {

            Rads = angle_type switch {
                AngleType.Degree => rads_or_degs.DegsToRads(),
                AngleType.Radian => rads_or_degs.WrapRads(),
                _ => throw new ArgumentOutOfRangeException(nameof(angle_type))
            };
            Degs = angle_type switch {
                AngleType.Degree => rads_or_degs.WrapDegs(),
                AngleType.Radian => Rads.RadsToDegs(),
                _ => throw new ArgumentOutOfRangeException(nameof(angle_type))
            };
            B = new(MathF.Cos(Rads), MathF.Sin(Rads));

        }

    }

}
