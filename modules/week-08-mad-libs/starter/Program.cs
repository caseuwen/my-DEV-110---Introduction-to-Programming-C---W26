/*******************************************************************************
- Course: DEV 110
- Instructor: Zak Brinlee
- Term: Winter 2026
-
- Programmer: YourName
- Assignment: Week 8: Mad Libs (Structure + Debugging)
-
- What does this program do?:
- Runs a two-template Mad Libs app that practices structure and debugging.
- */

using System;

namespace MadLibs;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Mad Libs: Structure + Debugging ===");
        Console.WriteLine();

        bool playAgain;
        do
        {
            StoryTemplate template = ChooseTemplate();
            Console.WriteLine();

            string[] words = CollectWords(template);

            string story = template.GenerateStory(words);
            Console.WriteLine(story);
            Console.WriteLine();

            playAgain = ReadYesNo("Play again? (y/n): ");
            Console.WriteLine();
        }
        while (playAgain);
    }

    // IMPORTANT for tests: "Choose a template" must appear again if the user enters an invalid choice.
    private static StoryTemplate ChooseTemplate()
    {
        int choice;

        while (true)
        {
            Console.WriteLine("Choose a template:");
            Console.WriteLine("1) Debugging at the Zoo");
            Console.WriteLine("2) The Standup Meeting");

            Console.Write("Enter choice (1-2): ");
            string input = Console.ReadLine() ?? string.Empty;

            if (int.TryParse(input, out choice) && choice >= 1 && choice <= 2)
            {
                break;
            }

            Console.WriteLine("Enter a whole number between 1 and 2.");
            Console.WriteLine();
        }

        // Template 1: Debugging at the Zoo (8 prompts)
        string[] prompts1 =
        {
            "Enter an adjective: ",
            "Enter animals (plural): ",
            "Enter a verb ending in -ing: ",
            "Enter a programming language: ",
            "Enter a debugging tool: ",
            "Enter a number: ",
            "Enter an emotion: ",
            "Enter an exclamation: "
        };

        string story1 =
            "At the zoo, I saw some {1} acting {0}.\n" +
            "They were {2} while coding in {3} and yelling \"{7}!\"\n" +
            "I pulled out my {4}, counted to {5}, and suddenly felt {6}.\n" +
            "Debugging at the zoo is wild.";

        // Template 2: The Standup Meeting (8 prompts)
        string[] prompts2 =
        {
            "Enter a name: ",
            "Enter an adjective: ",
            "Enter a noun: ",
            "Enter a past-tense verb: ",
            "Enter a number: ",
            "Enter a plural noun: ",
            "Enter a bug/issue: ",
            "Enter a snack/food: "
        };

        string story2 =
            "In standup, {0} gave a {1} update: the {2} was {3}.\n" +
            "They said it will take {4} more minutes and {5} will be ready.\n" +
            "But then a {6} showed up… so we grabbed {7} and got to work.";

        if (choice == 1)
        {
            return new StoryTemplate("Debugging at the Zoo", prompts1, story1);
        }

        return new StoryTemplate("The Standup Meeting", prompts2, story2);
    }

    private static string[] CollectWords(StoryTemplate template)
    {
        Logger.Info("Starting word collection...");

        string[] words = new string[template.Prompts.Length];

        for (int i = 0; i < template.Prompts.Length; i++)
        {
            words[i] = ReadNonEmptyString(template.Prompts[i]);
        }

        Console.WriteLine();
        return words;
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (input.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (input.Equals("n", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            Console.WriteLine("Please enter 'y' or 'n'.");
        }
    }

    private static int ReadIntInRange(string prompt, int min, int max)
    {
        int value;
        bool isValid;

        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;

            isValid = int.TryParse(input, out value) && value >= min && value <= max;

            if (!isValid)
            {
                Console.WriteLine($"Enter a whole number between {min} and {max}.");
            }
        }
        while (!isValid);

        return value;
    }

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

            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }
}
