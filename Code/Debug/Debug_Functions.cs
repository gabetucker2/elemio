using System;
using System.Reflection;

namespace elemio;

public static class Debug_Functions
{
    private static string[] printed_debug_messages = [];

    public static void Print(string message, bool essential = false)
    {
        if (Client_Settings.print_Essential_Debug_Only && !essential) {
            return; // Ignore non-essential debug log
        }

        if (Client_Settings.limit_Debug_Message_Repeats)
        {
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

    public static string Struct_To_String<T>(T struct_value, string procedural_note = "") where T : struct {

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
}
