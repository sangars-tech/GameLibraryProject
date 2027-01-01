namespace GameLibrary.UI;

// Each method repeats the question until the input is valid.
public static class InputHelper
{
    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            // null means the input stream was closed (e.g. Ctrl+Z).
            string input = Console.ReadLine() ?? throw new EndOfStreamException();
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            Console.WriteLine("This cannot be empty.");
        }
    }

    public static int ReadInt(string prompt, int min = 0)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int value) && value >= min) return value;
            Console.WriteLine($"Enter a whole number, {min} or more.");
        }
    }

    public static double ReadHours(string prompt)
    {
        while (true)
        {
            if (double.TryParse(ReadText(prompt), out double value) && double.IsFinite(value) && value >= 0)
                return value;
            Console.WriteLine("Enter a number, 0 or more.");
        }
    }
}