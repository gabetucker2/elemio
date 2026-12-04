using System;
using System.Reflection;

using static elemio.Coord_Structs;

namespace elemio;

internal static class Debug_Functions {
    private static string[] printed_debug_messages = [];

    internal static void Print(string message, bool essential = false) {

        if (Client_Settings.enable_Debug_Messages)
            return;

        if (Client_Settings.print_Essential_Debug_Only && !essential)
            return; // Ignore non-essential debug log

        if (Client_Settings.limit_Debug_Message_Repeats) {
            int message_repeat_count = 0;

            foreach (string printed_message in printed_debug_messages) {
                if (printed_message == message)
                    message_repeat_count++;
            }

            if (message_repeat_count >= Client_Settings.max_Debug_Message_Repeats)
                return;
        }

        System.Diagnostics.Debug.WriteLine(message);

        Array.Resize(ref printed_debug_messages, printed_debug_messages.Length + 1);
        printed_debug_messages[^1] = message;
    }

    internal static string Struct_To_String<T>(T struct_value, string procedural_note = "") where T : struct {

        string working_string = $"Struct"
            + (procedural_note == "" ? "" : $" '{procedural_note}'")
            + $", type '{typeof(T)}'\n";

        FieldInfo[] fields = typeof(T).GetFields(
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic
        );

        foreach (FieldInfo field in fields) {
            string name = field.Name;
            Type type = field.FieldType;
            object value = field.GetValue(struct_value);

            working_string += $"{name} | {type.Name} | {value}\n";
        }

        return working_string;
    }

    internal static void Exception_For_Agnostic_Coords(CoordSpace Coord_Space) {
        if (Coord_Space == CoordSpace.AgnosticSpace) {
            throw new Exception("Illegal access for Coords with agnostic CoordSpace type");
        }
    }

    internal static void Exception_For_Incongruent_CoordSpace(CoordSpace A, CoordSpace B) {
        if (A != B)
            throw new Exception($"CoordSpace types don't match ({A} != {B})");
    }

    internal static void Exception_For_Incongruent_CoordSpace(Coords1 A, Coords1 B) {
        if (A.Coord_Space != B.Coord_Space)
            throw new Exception($"CoordSpace types don't match ({A.Coord_Space} != {B.Coord_Space})");
    }

    internal static void Exception_For_Incongruent_CoordSpace(Coords2 A, Coords2 B) {
        if (A.Coord_Space != B.Coord_Space)
            throw new Exception($"CoordSpace types don't match ({A.Coord_Space} != {B.Coord_Space})");
    }

    internal static void Force_Exception_For_Coords(CoordSpace Coord_Space) {
        Exception_For_Agnostic_Coords(Coord_Space);
        throw new Exception("Coords not agnostic, but something else went wrong");

        // Example:
        //Debug_Functions.Force_Exception_For_Coords(these_coords.Coord_Space);
        //throw new Exception(); // Make compiler happy
    }

}
