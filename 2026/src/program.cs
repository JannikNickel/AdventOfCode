using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace AdventOfCode2026;

internal static class Program
{
    private const ConsoleColor DefaultColor = ConsoleColor.DarkGray;
    private const ConsoleColor ResultColor = ConsoleColor.White;

    static void Main(string[] args)
    {
        Console.ForegroundColor = DefaultColor;

        IEnumerable<SolutionBase>? solutions = null;
        if(args is ["--day" or "-d", string dayArg] && int.TryParse(dayArg, out int day) && day >= 1 && day <= SolutionBase.SolutionLimit)
        {
            SolutionBase? solution = SolutionBase.GetSolution(day);
            solutions = solution != null ? [solution] : null;
        }
        else if(args is ["--all" or "-a"])
        {
            solutions = SolutionBase.Solutions();
        }

        if(solutions == null)
        {
            Console.WriteLine("Fallback to last solution!");

            SolutionBase? solution = Enumerable.Range(1, SolutionBase.SolutionLimit).Reverse().Select(SolutionBase.GetSolution).FirstOrDefault(n => n != null);
            if(solution == null)
            {
                Console.WriteLine("No solutions found!");
                Console.ReadKey();
                return;
            }

            solutions = [solution];
            Console.WriteLine();
        }

        foreach(SolutionBase solution in solutions)
        {
            Console.WriteLine($"Solution {solution.Day:D2} - {solution.Title}");
            Solve(solution, 1);
            Solve(solution, 2);
        }
    }

    private static void Solve(SolutionBase solution, int part)
    {
        Console.WriteLine($"Solving Part {part}...");
        Stopwatch sw = Stopwatch.StartNew();
        object? result = part == 1 ? solution.SolveFirst() : solution.SolveSecond();
        sw.Stop();
        Console.WriteLine($"Solved Part {part} ({sw.Elapsed.TotalMilliseconds:F3} ms)");
        Console.WriteLine("Result:");
        Console.ForegroundColor = ResultColor;
        Console.WriteLine(result ?? "null");
        Console.ForegroundColor = DefaultColor;
        Console.WriteLine();
    }
}