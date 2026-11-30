using System;
using System.Collections.Generic;

namespace AdventOfCode2026;

public abstract class SolutionBase
{
    public const int SolutionLimit = 12;
    private const string InputDir = "./input/";

    public int Day { get; }
    public string Title { get; }
    protected Input Input { get; }

    protected SolutionBase(int day, string title)
    {
        Day = day;
        Title = title;
        Input = new Input($"{InputDir}{Day:D2}.txt");
    }

    public abstract object? SolveFirst();
    public abstract object? SolveSecond();

    public static SolutionBase? GetSolution(int day)
    {
        Type? type = Type.GetType($"{nameof(AdventOfCode2026)}.Day{day:D2}.Solution");
        return type != null ? Activator.CreateInstance(type) as SolutionBase : null;
    }

    public static IEnumerable<SolutionBase> Solutions()
    {
        for(int i = 1; i <= SolutionLimit; i++)
        {
            if(GetSolution(i) is SolutionBase solution)
            {
                yield return solution;
            }
        }
    }
}
