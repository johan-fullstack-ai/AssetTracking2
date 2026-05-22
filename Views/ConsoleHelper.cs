using System.Globalization;
using System.Text.RegularExpressions;

namespace AssetTracking2.Views;

/// <summary>
/// Shared ANSI styling constants and safe console input helpers used by all views.
/// </summary>
internal static class ConsoleHelper
{
    // ANSI escape sequences — keep as named constants so callers stay readable.
    internal const string Magenta = "\x1b[95m";
    internal const string Green = "\x1b[32m";
    internal const string Yellow = "\x1b[33m";
    internal const string Red = "\x1b[31m";
    internal const string Cyan = "\x1b[36m";
    internal const string Bold = "\x1b[1m";
    internal const string Reset = "\x1b[0m";

    internal static string StatusColor(string status) => status switch
    {
        "RED" => Red,
        "YELLOW" => Yellow,
        _ => Green,
    };

    internal static void ClearScreen()
    {
        Console.Clear();
        Console.SetCursorPosition(0, 0);
        Console.CursorVisible = false;
    }

    internal static void WriteMenuOption(char key, string label)
        => Console.WriteLine($"  ({Magenta}{key}{Reset}) {label}");

    internal static void WaitForKeypress(string message = "Press any key to continue...")
    {
        Console.CursorVisible = false;
        Console.WriteLine(message);
        _ = Console.ReadKey(true);
    }

    /// <summary>Reads a trimmed line; returns empty string on Enter.</summary>
    internal static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        Console.CursorVisible = true;
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.CursorVisible = false;
        return input;
    }

    /// <summary>Loops until the user enters a non-empty string containing at least one letter.</summary>
    internal static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            string value = ReadInput(prompt);
            if (!string.IsNullOrWhiteSpace(value) && value.Any(char.IsLetter))
                return value;
            Console.WriteLine($"  {Red}Input must contain at least one letter.{Reset}");
        }
    }

    /// <summary>Loops until the user enters an integer in [min, max].</summary>
    internal static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            Console.CursorVisible = true;
            string? input = Console.ReadLine()?.Trim();
            Console.CursorVisible = false;

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"  {Red}Enter a number between {min} and {max}.{Reset}");
        }
    }

    /// <summary>Loops until the user enters a positive decimal. Returns null on empty Enter (skip).</summary>
    internal static decimal? ReadDecimalPositive(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            Console.CursorVisible = true;
            string? input = Console.ReadLine()?.Trim();
            Console.CursorVisible = false;

            if (string.IsNullOrWhiteSpace(input)) return null;

            if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val) && val > 0)
                return val;

            Console.WriteLine($"  {Red}Enter a positive number or press Enter to skip.{Reset}");
        }
    }

    /// <summary>
    /// Returns null on empty Enter (cancel/skip). Rejects future dates.
    /// Expects yyyy-MM-dd format.
    /// </summary>
    internal static DateTime? ReadPastDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            Console.CursorVisible = true;
            string? input = Console.ReadLine()?.Trim();
            Console.CursorVisible = false;

            if (string.IsNullOrWhiteSpace(input)) return null;

            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime dt))
            {
                if (dt <= DateTime.Today) return dt;
                Console.WriteLine($"  {Red}Date cannot be in the future.{Reset}");
            }
            else
            {
                Console.WriteLine($"  {Red}Use format yyyy-MM-dd.{Reset}");
            }
        }
    }

    /// <summary>
    /// Returns null on empty Enter (cancel/skip). Accepts any date including future.
    /// Expects yyyy-MM-dd format (warranty end dates may be future-dated).
    /// </summary>
    internal static DateTime ReadAnyDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            Console.CursorVisible = true;
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.CursorVisible = false;

            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime dt))
            {
                return dt;
            }

            Console.WriteLine($"  {Red}Invalid date format. Use format yyyy-MM-dd. Please try again.{Reset}");
        }
    }

    /// <summary>Displays a numbered list of enum values and returns the chosen one.</summary>
    internal static T ReadEnum<T>(string fieldName) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();
        Console.WriteLine($"  Select {fieldName}:");
        for (int i = 0; i < values.Length; i++)
            Console.WriteLine($"    {Magenta}{i + 1}{Reset}. {values[i]}");

        int choice = ReadIntInRange("  Choice: ", 1, values.Length);
        return values[choice - 1];
    }

    /// <summary>
    /// Displays a numbered list and returns the chosen value,
    /// or null when the user presses Enter to keep the current value.
    /// </summary>
    internal static T? ReadEnumOptional<T>(string fieldName, T current) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();
        Console.WriteLine($"  Select {fieldName} (Enter to keep '{current}'):");
        for (int i = 0; i < values.Length; i++)
            Console.WriteLine($"    {Magenta}{i + 1}{Reset}. {values[i]}");

        Console.Write("  Choice: ");
        Console.CursorVisible = true;
        string? input = Console.ReadLine()?.Trim();
        Console.CursorVisible = false;

        if (string.IsNullOrWhiteSpace(input)) return null;

        if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int choice)
            && choice >= 1 && choice <= values.Length)
        {
            return values[choice - 1];
        }

        Console.WriteLine($"  {Red}Invalid choice; keeping current value.{Reset}");
        return null;
    }

    /// <summary>
    /// Allows letters (including åäö), numbers, spaces, hyphens, and periods.
    /// Length: Between 1 and <paramref name="maxLength"/> characters. ^ and $ ensure that the entire string is matched.
    /// </summary>
    internal static string? ProductValidator(string prompt, int maxLength = 50)
    {
        Console.Write(prompt);
        Console.CursorVisible = true;
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.CursorVisible = false;

        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        bool isValid = Regex.IsMatch(input, $@"^[A-Za-z0-9åäöÅÄÖ\s\-\.]{{1,{maxLength}}}$");

        return isValid ? input : null;
    }
}