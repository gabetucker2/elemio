using Microsoft.Xna.Framework;
using System;

using static elemio.Camera_Handler;

namespace elemio;

internal static class Coord_Structs {

    // Coords1 ~ Coords1 ~ Coords1 ~ Coords1 ~ Coords1 ~ Coords1 ~ Coords1 ~ Coords1

    internal struct Coords1 {

        internal Coord_Space_Enums Coord_Space { get; private set; }
        internal Coord_Dimension_Enums Coord_Dimension { get; private set; }

        internal float F;
        internal float F_Camera_Space {
            readonly get {
                if (Coord_Space == Coord_Space_Enums.Agnostic_Space) {
                    throw new Exception("Tried to acces F_Camera_Space with agnostic Coords.");
                }
                return field;
            }
            private set;
        }
        internal float F_Global_Space {
            readonly get {
                if (Coord_Space == Coord_Space_Enums.Agnostic_Space) {
                    throw new Exception("Tried to acces F_Global_Space with agnostic Coords.");
                }
                return field;
            }
            private set;
        }

        private void Construct_Respective_Coords(
            Coord_Space_Enums _Coord_Space,
            Coord_Dimension_Enums _Coord_Dimension) {

            Coord_Space = _Coord_Space;
            Coord_Dimension = (Coord_Dimension_Enums)_Coord_Dimension;

            // global-space coord = camera-space coord + camera-space origin in global coords
            // camera-space coord = global-space coord - camera-space origin in global coords

            if (_Coord_Space == Coord_Space_Enums.Camera_Space) {

                F_Camera_Space = F;

                F_Global_Space =
                    F_Camera_Space
                    + Get_Camera_Global_Center_Component(Coord_Dimension);

            }
            else if (_Coord_Space == Coord_Space_Enums.Global_Space) {

                F_Global_Space = F;

                F_Camera_Space =
                    F_Global_Space
                    - Get_Camera_Global_Center_Component(Coord_Dimension);

            }
            else {
                throw new Exception($"_Coord_Space value ({_Coord_Space}) not a valid type.");
            }

        }

        private static float Get_Camera_Global_Center_Component(
            Coord_Dimension_Enums _Coord_Dimension) {

            return _Coord_Dimension switch {
                Coord_Dimension_Enums.X => Main_Camera.Global_Rect.center.X.F,
                Coord_Dimension_Enums.Y => Main_Camera.Global_Rect.center.Y.F,
                _ => throw new ArgumentOutOfRangeException(nameof(_Coord_Dimension))
            };
        }

        internal Coords1(
            Coord_Space_Enums _Coord_Space,
            Coord_Dimension_Enums _Coord_Dimension,
            float _coords_of_that_type) {

            F = _coords_of_that_type;
            Construct_Respective_Coords(_Coord_Space, _Coord_Dimension);

        }

        internal Coords1(
            Coord_Space_Enums _Coord_Space,
            Coord_Dimension_Enums _Coord_Dimension,
            Coords1 _coords_of_that_type) {

            F = _coords_of_that_type.F;
            Construct_Respective_Coords(_Coord_Space, _Coord_Dimension);

        }

    }

    // Coords2 ~ Coords2 ~ Coords2 ~ Coords2 ~ Coords2 ~ Coords2 ~ Coords2 ~ Coords2

    internal struct Coords2 {

        internal Coord_Space_Enums Coord_Space { get; private set; }

        internal Vector2 V2 { get; private set; }
        internal Coords1 X { get; private set; }
        internal Coords1 Y { get; private set; }
        internal Vector2 V2_Camera_Space {
            readonly get {
                Debug_Functions.Exception_For_Agnostic_Coords(Coord_Space);
                return field;
            }
            private set;
        }
        internal Vector2 V2_Global_Space {
            readonly get {
                Debug_Functions.Exception_For_Agnostic_Coords(Coord_Space);
                return field;
            }
            private set;
        }

        private void Construct_Respective_Coords(Coord_Space_Enums _Coord_Space) {

            Coord_Space = _Coord_Space;

            // global-space coord = camera-space coord + camera-space origin in global coords
            // camera-space coord = global-space coord - camera-space origin in global coords

            if (_Coord_Space == Coord_Space_Enums.Camera_Space) {

                V2_Camera_Space = V2;

                V2_Global_Space = V2_Camera_Space + Main_Camera.Global_Rect.center.V2;

            }
            else if (_Coord_Space == Coord_Space_Enums.Global_Space) {

                V2_Global_Space = V2;

                V2_Camera_Space = V2_Global_Space - Main_Camera.Global_Rect.center.V2;

            }
            else if (_Coord_Space == Coord_Space_Enums.Agnostic_Space) {

                V2_Camera_Space = V2_Global_Space - Main_Camera.Global_Rect.center.V2;

            }
            else {
                throw new Exception($"_Coord_Space value ({_Coord_Space}) not a valid type.");
            }
            X = new(Coord_Space, Coord_Dimension_Enums.X, V2.X);
            Y = new(Coord_Space, Coord_Dimension_Enums.Y, V2.Y);

        }

        internal Coords2(Coords2 _coords_of_that_type) {

            V2 = _coords_of_that_type.V2;
            Construct_Respective_Coords(_coords_of_that_type.Coord_Space);

        }

        internal Coords2(
            Coord_Space_Enums _Coord_Space,
            Vector2 _coords_of_that_type) {

            V2 = _coords_of_that_type;
            Construct_Respective_Coords(_Coord_Space);

        }

        internal Coords2(
            Coord_Space_Enums _Coord_Space,
            Coords1 _coords_of_that_type_1,
            Coords1 _coords_of_that_type_2) {

            V2 = new Vector2(_coords_of_that_type_1.F, _coords_of_that_type_2.F);
            Construct_Respective_Coords(_Coord_Space);

        }

        internal Coords2(
            Coord_Space_Enums _Coord_Space,
            float _coords_of_that_type_1,
            float _coords_of_that_type_2) {

            V2 = new Vector2(_coords_of_that_type_1, _coords_of_that_type_2);
            Construct_Respective_Coords(_Coord_Space);

        }

    }

    internal static Coords2 To_Space_As_New(this Coords2 these_coords, Coord_Space_Enums _New_Coord_Space) {

        if (these_coords.Coord_Space != _New_Coord_Space) {

            Coord_Space_Enums New_Coord_Space;
            Vector2 coords_new;

            switch (these_coords.Coord_Space) {
                case Coord_Space_Enums.Camera_Space:
                    New_Coord_Space = Coord_Space_Enums.Global_Space;
                    coords_new = these_coords.V2_Global_Space;
                    break;
                case Coord_Space_Enums.Global_Space:
                    New_Coord_Space = Coord_Space_Enums.Camera_Space;
                    coords_new = these_coords.V2_Camera_Space;
                    break;
                default:
                    Debug_Functions.Force_Exception_For_Coords(these_coords.Coord_Space);
                    throw new Exception(); // Make compiler happy

            }

            return new(
                New_Coord_Space,
                coords_new
            );
        }

        return these_coords;

    }

    internal static Coords1 To_Coords1(this Coords2 c2, Coord_Dimension_Enums Coord_Dimension_To_Output) {

        if (Coord_Dimension_To_Output == Coord_Dimension_Enums.X)
            return new Coords1(c2.Coord_Space, Coord_Dimension_Enums.X, c2.X);

        else if (Coord_Dimension_To_Output == Coord_Dimension_Enums.Y)
            return new Coords1(c2.Coord_Space, Coord_Dimension_Enums.Y, c2.Y);

        throw new Exception("Coord_Dimension_Enums type is invalid.");

    }

    internal static Vector2 To_Vector2(this Coords2 these_coords) {

        if (these_coords.Coord_Space == Coord_Space_Enums.Camera_Space)
            return these_coords.V2_Camera_Space;

        else if (these_coords.Coord_Space == Coord_Space_Enums.Global_Space)
            return these_coords.V2_Global_Space;

        Debug_Functions.Force_Exception_For_Coords(these_coords.Coord_Space);
        throw new Exception(); // Make compiler happy

    }

}
