/*******************************************************************************
- Course: DEV 110
- Instructor: Zak Brinlee
- Term: Winter 2026
-
- Programmer: YourName
- Assignment: Week 9: Score Stats (Methods + LINQ)
-
- What does this program do?:
- Defines a ScoreReport class students complete using LINQ methods.
- */

using System.Globalization;
using System.Linq;

namespace ScoreStats;

internal class ScoreReport
{
    private readonly int[] _scores;

    public ScoreReport(int[] scores, int threshold)
    {
        _scores = scores;
        Threshold = threshold;
    }

    public int Threshold { get; }

    public int Count => _scores.Length;

    public void PrintReport()
    {
        PrintBasicStats();
        PrintPassingFailingCounts();
        Console.WriteLine();
        PrintScoresSorted();
        PrintTopScores(3);
        PrintPassingScores();
        PrintFailingScores();
    }

    private void PrintBasicStats()
    {
        int min = _scores.Min();
        int max = _scores.Max();
        double average = _scores.Average();

        Console.WriteLine($"Count: {Count}");
        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max}");
        Console.WriteLine($"Average: {average.ToString("F1", CultureInfo.InvariantCulture)}");
    }

    private void PrintPassingFailingCounts()
    {
        int passingCount = _scores.Count(score => score >= Threshold);
        int failingCount = _scores.Count(score => score < Threshold);

        Console.WriteLine($"Passing (>={Threshold}): {passingCount}");
        Console.WriteLine($"Failing (<{Threshold}): {failingCount}");
    }

    private void PrintScoresSorted()
    {
        int[] sorted = _scores.OrderBy(score => score).ToArray();
        Console.WriteLine($"Sorted (asc): {string.Join(", ", sorted)}");
    }

    private void PrintTopScores(int topCount)
    {
        int[] top = _scores
            .OrderByDescending(score => score)
            .Take(topCount)
            .ToArray();

        Console.WriteLine($"Top {topCount}: {string.Join(", ", top)}");
    }

    private void PrintPassingScores()
    {
        int[] passingScores = _scores
            .Where(score => score >= Threshold)
            .OrderByDescending(score => score)
            .ToArray();

        Console.WriteLine($"Passing scores (desc): {string.Join(", ", passingScores)}");
    }

    private void PrintFailingScores()
    {
        int[] failingScores = _scores
            .Where(score => score < Threshold)
            .OrderByDescending(score => score)
            .ToArray();

        Console.WriteLine($"Failing scores (desc): {string.Join(", ", failingScores)}");
    }
}
