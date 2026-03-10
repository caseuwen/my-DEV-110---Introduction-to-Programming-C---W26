/*******************************************************************************
- Course: DEV 110
- Instructor: Zak Brinlee
- Term: Winter 2026
-
- Programmer: YourName
- Assignment: Week 9: Score Stats (Methods + LINQ)
-
- What does this program do?:
- Prompts for test scores and prints summary stats using methods and LINQ.
- */

using System.Globalization;
using System.Linq;

namespace ScoreStats;

/// <summary>
/// Main program class for the Score Stats application.
/// This week's focus: implementing LINQ-based report methods in the ScoreReport class.
/// All input/parsing helper methods are provided below.
/// </summary>
public class Program
{
    /// <summary>
    /// Entry point for the application.
    /// Runs a loop that allows the user to analyze multiple sets of scores.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Score Stats: Methods + LINQ ===");
        Console.WriteLine();

        bool analyzeAgain;
        do
        {
            RunOneAnalysis();
            Console.WriteLine();

            analyzeAgain = ReadYesNo("Analyze another set? (y/n): ");
            Console.WriteLine();
        }
        while (analyzeAgain);
    }

    /// <summary>
    /// Runs one complete score analysis cycle.
    /// </summary>
    private static void RunOneAnalysis()
    {
        int[] scores = ReadScoresCsv("Enter scores (comma-separated 0-100): ");
        int threshold = ReadIntInRange("Enter passing threshold (0-100): ", 0, 100);
        Console.WriteLine();

        ScoreReport report = new ScoreReport(scores, threshold);
        report.PrintReport();
    }

    /// <summary>
    /// Reads and validates a comma-separated list of scores from user input.
    /// </summary>
    /// <param name="prompt">The prompt to display to the user.</param>
    /// <returns>An array of valid scores (0-100).</returns>
    private static int[] ReadScoresCsv(string prompt)
    {
        while (true)
        {
            string line = ReadNonEmptyString(prompt);

            if (TryParseScores(line, out int[] scores))
            {
                return scores;
            }
        }
    }

    /// <summary>
    /// Attempts to parse a comma-separated string into an array of valid scores.
    /// </summary>
    /// <param name="input">The comma-separated input string.</param>
    /// <param name="scores">Output parameter that receives the parsed scores if successful.</param>
    /// <returns>True if parsing succeeded and all scores are valid (0-100); false otherwise.</returns>
    private static bool TryParseScores(string input, out int[] scores)
    {
        scores = Array.Empty<int>();

        string[] pieces = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (pieces.Length == 0)
        {
            return false;
        }

        List<int> parsed = new List<int>();

        foreach (string piece in pieces)
        {
            string trimmed = piece.Trim();
            bool isInt = int.TryParse(trimmed, out int value);

            if (!isInt || value < 0 || value > 100)
            {
                return false;
            }

            parsed.Add(value);
        }

        scores = parsed.ToArray();
        return scores.Length > 0;
    }

    /// <summary>
    /// Reads an integer from the user and validates it's within a specified range.
    /// </summary>
    /// <param name="prompt">The prompt to display to the user.</param>
    /// <param name="min">The minimum acceptable value (inclusive).</param>
    /// <param name="max">The maximum acceptable value (inclusive).</param>
    /// <returns>A valid integer within [min, max].</returns>
    private static int ReadIntInRange(string prompt, int min, int max)
    {
        int value;
        bool isValid;

        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;
            isValid = int.TryParse(input, out value);
        }
        while (!isValid || value < min || value > max);

        return value;
    }

    /// <summary>
    /// Reads a yes/no response from the user.
    /// </summary>
    /// <param name="prompt">The prompt to display to the user.</param>
    /// <returns>True if user entered 'y'; false if user entered 'n'.</returns>
    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (string.Equals(input, "y", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(input, "n", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Reads a non-empty string from the user.
    /// </summary>
    /// <param name="prompt">The prompt to display to the user.</param>
    /// <returns>A non-empty, trimmed string.</returns>
    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }
        }
    }
}
