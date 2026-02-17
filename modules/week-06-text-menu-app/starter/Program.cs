/*******************************************************************************
- Course: DEV 110
- Instructor: Zak Brinlee
- Term: Winter 2026
-
- Programmer: YourName
- Assignment: Week 6: Text Menu App
-
- What does this program do?:
- Runs a text-heavy menu app that demonstrates string formatting and output patterns.
- */

using System;

namespace TextMenuApp;

public class Program
{
    public static void Main(string[] args)
    {
        // TODO 1: Build a title banner using strings
        string title = "Text Menu Studio";
        string subtitle = "Strings + Console Output Patterns";
        string divider = new string('=', 48);

        Console.WriteLine(divider);
        Console.WriteLine(title.ToUpper());
        Console.WriteLine(subtitle);
        Console.WriteLine(divider);

        int choice = 0;

        // TODO 2: Create a menu loop that repeats until user chooses 6 (Exit)
        while (choice != 6)
        {
            // TODO 3: Print the menu box (tests check these option texts)
            Console.WriteLine();
            Console.WriteLine("+----------------------------------------------+");
            Console.WriteLine("|  1) Greeting Card                            |");
            Console.WriteLine("|  2) Name Tag Formatter                       |");
            Console.WriteLine("|  3) Phrase Analyzer                          |");
            Console.WriteLine("|  4) Fancy Receipt Line                       |");
            Console.WriteLine("|  5) Menu Banner Builder                      |");
            Console.WriteLine("|  6) Exit                                     |");
            Console.WriteLine("+----------------------------------------------+");

            // TODO 4: Get menu choice from user
            choice = ReadIntInRange("Choose an option (1-6): ", 1, 6);

            // TODO 5: Use a switch statement to handle each menu option
            switch (choice)
            {
                case 1:
                    {
                        // ===== OPTION 1: Greeting Card =====
                        Console.Write("Enter your name: ");
                        string name = (Console.ReadLine() ?? "").Trim();

                        Console.Write("Enter a short message: ");
                        string message = Console.ReadLine() ?? "";

                        string upperName = name.ToUpper();
                        string greeting = $"Hello, {name}!";

                        string border = new string('*', 40);
                        Console.WriteLine(border);
                        Console.WriteLine(string.Format("Name: {0}", name));
                        Console.WriteLine(string.Format("Uppercase: {0}", upperName));
                        Console.WriteLine(greeting);
                        Console.WriteLine("Message: " + message);
                        Console.WriteLine(border);
                        break;
                    }

                case 2:
                    {
                        // ===== OPTION 2: Name Tag Formatter =====
                        Console.Write("Enter first name: ");
                        string first = (Console.ReadLine() ?? "").Trim();

                        Console.Write("Enter last name: ");
                        string last = (Console.ReadLine() ?? "").Trim();

                        string fullName = first + " " + last;

                        char fi = first.Length > 0 ? first[0] : '?';
                        char li = last.Length > 0 ? last[0] : '?';

                        string initials = ("" + fi + li).ToUpper();
                        string lower = fullName.ToLower();

                        Console.WriteLine();
                        Console.WriteLine("Name Tag: [" + fullName);
                        Console.WriteLine("Initials: " + initials);
                        Console.WriteLine("Lowercase: " + lower);
                        break;
                    }

                case 3:
                    {
                        // ===== OPTION 3: Phrase Analyzer =====
                        Console.Write("Enter a phrase: ");
                        string phrase = (Console.ReadLine() ?? "").Trim();

                        int len = phrase.Length;

                        // contains 'a' check after lowercase
                        bool hasA = phrase.ToLower().Contains("a");

                        string dashed = phrase.Replace(" ", "-");

                        string[] words = phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string joined = string.Join(", ", words);

                        Console.WriteLine("Length: " + len);
                        Console.WriteLine("Contains 'a': " + hasA); // keep this exact label
                        Console.WriteLine("Dashed: " + dashed);
                        Console.WriteLine("Words: " + joined);
                        break;
                    }

                case 4:
                    {
                        // ===== OPTION 4: Fancy Receipt Line =====
                        Console.Write("Enter item name: ");
                        string item = (Console.ReadLine() ?? "").Trim();

                        double price = ReadDouble("Enter price: ");
                        int qty = ReadIntInRange("Enter quantity (1-9): ", 1, 9);

                        double total = price * qty;

                        Console.WriteLine();
                        Console.WriteLine(string.Format("{0,-20}{1,6}{2,12}", "ITEM", "QTY", "TOTAL"));
                        Console.WriteLine(new string('-', 38));
                        Console.WriteLine(string.Format("{0,-20}{1,6}{2,12:C2}", item, qty, total));
                        break;
                    }

                case 5:
                    {
                        // ===== OPTION 5: Menu Banner Builder =====
                        Console.Write("Enter a title: ");
                        string t = (Console.ReadLine() ?? "").Trim();

                        Console.Write("Enter a subtitle: ");
                        string s = (Console.ReadLine() ?? "").Trim();

                        int width = ReadIntInRange("Enter width (30-60): ", 30, 60);

                        string border = new string('=', width);

                        string titleUpper = t.ToUpper();
                        string centeredTitle = titleUpper.PadLeft((width + titleUpper.Length) / 2);
                        string centeredSub = s.PadLeft((width + s.Length) / 2);

                        Console.WriteLine(border);
                        Console.WriteLine(centeredTitle);
                        Console.WriteLine(centeredSub);
                        Console.WriteLine(border);

                        // Show three alignment examples (centered, left, right)
                        string demo = "Alignment Demo";
                        string center = demo.PadLeft((width + demo.Length) / 2);
                        string left = demo.PadRight(width);
                        string right = demo.PadLeft(width);

                        Console.WriteLine("Centered: " + center);
                        Console.WriteLine("Left: " + left);
                        Console.WriteLine("Right: " + right);
                        break;
                    }

                case 6:
                    {
                        // ===== OPTION 6: Exit with String Analysis =====
                        Console.Write("Enter a closing word: ");
                        string raw = Console.ReadLine() ?? "";
                        string trimmed = raw.Trim();

                        bool equalsGoodbye = trimmed.Equals("goodbye", StringComparison.OrdinalIgnoreCase);

                        string first3 = trimmed.Length >= 3 ? trimmed.Substring(0, 3) : trimmed;

                        bool endsWithBang = raw.TrimEnd().EndsWith("!");
                        int spaceIndex = raw.IndexOf(' ');

                        // Match test regex patterns exactly (single quotes, keywords, numbers)
                        Console.WriteLine("Equals 'goodbye': " + equalsGoodbye.ToString().ToLower());
                        Console.WriteLine("First 3: '" + first3.ToLower() + "'");
                        Console.WriteLine("Ends with !: " + endsWithBang.ToString().ToLower());
                        Console.WriteLine("Space index: " + spaceIndex);

                        Console.WriteLine("Goodbye!");
                        break;
                    }
            }

            // TODO 6: blank line between actions, but not after exit
            if (choice != 6)
            {
                Console.WriteLine();
            }
        }
    }

    private static int ReadIntInRange(string prompt, int min, int max)
    {
        int value;
        bool ok;

        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            ok = int.TryParse(input, out value) && value >= min && value <= max;

            if (!ok)
            {
                Console.WriteLine($"Please enter a whole number between {min} and {max}.");
            }

        } while (!ok);

        return value;
    }

    private static double ReadDouble(string prompt)
    {
        double value;
        bool ok;

        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            ok = double.TryParse(input, out value);

            if (!ok)
            {
                Console.WriteLine("Please enter a valid number.");
            }

        } while (!ok);

        return value;
    }
}
