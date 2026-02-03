using System;

namespace ProfileCard
{
    public class Program
    {
        const int CURRENT_YEAR = 2026;

        public static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║         STUDENT PROFILE CARD               ║");
            Console.WriteLine("╚════════════════════════════════════════════╝\n");

            string fullName = ReadNonEmptyString("Full name: ");
            string hometown = ReadNonEmptyString("Hometown (city, state): ");
            string favoriteColor = ReadNonEmptyString("Favorite color: ");
            string dreamJob = ReadNonEmptyString("Dream job: ");

            string major = ReadNonEmptyString("Major/field of study: ");
            double gpa = ReadDoubleInRange("Current GPA (0.0 - 4.0): ", 0.0, 4.0);
            int graduationYear = ReadIntInRange("Graduation year (e.g., 2026): ", 1900, 3000);
            bool isFullTime = ReadYesNo("Are you a full-time student? (yes/no): ");

            int age = ReadIntInRange("Age (years): ", 0, 130);
            double heightInches = ReadDoubleInRange("Height in inches: ", 0.0, 1200.0);
            int favoriteNumber = ReadIntInRange("Favorite number: ", int.MinValue, int.MaxValue);

            int birthYear = CURRENT_YEAR - age;
            int yearsToGraduation = graduationYear - CURRENT_YEAR;

            int totalInchesRounded = (int)Math.Round(heightInches, MidpointRounding.AwayFromZero);
            int heightFeet = totalInchesRounded / 12;
            int heightRemainingInches = totalInchesRounded % 12;

            bool isHonorStudent = gpa >= 3.5;
            int ageInMonths = age * 12;

            Console.WriteLine("\n═══════════════════════════════════════════");
            Console.WriteLine(Center("PROFILE SUMMARY", 43));
            Console.WriteLine("═══════════════════════════════════════════");

            PrintSectionHeader("PERSONAL INFORMATION");
            PrintLabelValue("Full Name", fullName);
            PrintLabelValue("Hometown", hometown);
            PrintLabelValue("Favorite Color", favoriteColor);
            PrintLabelValue("Dream Job", dreamJob);

            PrintSectionHeader("ACADEMIC DETAILS");
            PrintLabelValue("Major", major);
            PrintLabelValue("GPA", gpa.ToString("F2"));
            PrintLabelValue("Graduation Year", graduationYear.ToString());
            PrintLabelValue("Full-Time Student", isFullTime ? "Yes" : "No");

            PrintSectionHeader("ADDITIONAL DETAILS");
            PrintLabelValue("Age", age.ToString());
            PrintLabelValue("Height", $"{totalInchesRounded} in ({heightFeet} ft {heightRemainingInches} in)");
            PrintLabelValue("Favorite Number", favoriteNumber.ToString());

            PrintSectionHeader("CALCULATED STATISTICS");
            PrintLabelValue("Birth Year", birthYear.ToString());
            PrintLabelValue("Years to Graduation", yearsToGraduation.ToString());
            PrintLabelValue("Honor Student", isHonorStudent ? "Yes (GPA ≥ 3.5)" : "No");
            PrintLabelValue("Age in Months", ageInMonths.ToString());

            Console.WriteLine("\n═══════════════════════════════════════════");
            Console.WriteLine("Profile complete! Good luck with your studies!");
        }

        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Please enter something (cannot be blank).");
            }
        }

        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Please enter a valid whole number from {min} to {max}.");
            }
        }

        static double ReadDoubleInRange(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out double value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Please enter a valid number from {min} to {max}.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();

                if (answer == "yes" || answer == "y") return true;
                if (answer == "no" || answer == "n") return false;

                Console.WriteLine("Please type yes/no (or y/n).");
            }
        }

        static void PrintSectionHeader(string title)
        {
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine(Center(title, 43));
            Console.WriteLine("-------------------------------------------");
        }

        static void PrintLabelValue(string label, string value)
        {
            Console.WriteLine($"{label.PadRight(18)}: {value}");
        }

        static string Center(string text, int width)
        {
            if (text.Length >= width) return text;
            int leftPadding = (width - text.Length) / 2;
            return new string(' ', leftPadding) + text;
        }
    }
}
