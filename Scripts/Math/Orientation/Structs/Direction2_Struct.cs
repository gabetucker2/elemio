using System;
using Microsoft.Xna.Framework;

using static elemio.Vector2Line_Struct;
using static elemio.Coord_Structs;

namespace elemio;

internal static class Direction_Struct {
    internal struct Direction2 {

        // <-A,B-> is a unit delta in a unit circle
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

        private float? _Degs;
        internal float Degs { // Cannot construct with degs; cosmetic only
            get {
                _Degs ??= Rads.RadsToDegs();
                return _Degs.Value;
            }
        }

        private Direction2 ConstructFromV2(Vector2 v2) {

            B = v2;
            
            // (x,y) on unit circle = (cos(theta), sin(theta))
            //   => x = cos(theta)
            //   => arccos(x) = arccos(cos(theta))
            //   => arccos(x) = theta
            Rads = MathF.Acos(v2.X).WrapRads();

            return this;
        }

        private Direction2 ConstructFromRads(float theta) {

            Rads = theta.WrapRads();

            // (x,y) on unit circle = (cos(theta), sin(theta))
            B = new(MathF.Cos(theta), MathF.Sin(theta));

            return this;
        }

        public Direction2() => ConstructFromV2(Server_Settings.Default_Direction_V2);
        public Direction2(Vector2 __V2) => ConstructFromV2(__V2);
        public Direction2(float __X, float __Y) => ConstructFromV2(new Vector2(__X, __Y));
        public Direction2(Vector2Line __V2L) => ConstructFromV2(__V2L.Delta_V2);
        public Direction2(float __Theta) => ConstructFromRads(__Theta);

    }

    // Functions
    internal static Direction2 Plus(this Direction2 a, Direction2 b) => new(a.Theta + b.Theta);
    internal static Direction2 RotateBy(this Direction2 a, Direction2 b) => Plus(a, b);
    internal static Direction2 RotateBy(this Direction2 a, float theta) => new(a.Theta + theta);

}
