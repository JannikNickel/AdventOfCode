using System;
using System.Linq;

namespace AdventOfCode2026.Day01;

public class Solution() : SolutionBase(1, "Dusty Shed")
{
    public override object? SolveFirst() => Solve(n => n);
    public override object? SolveSecond() => Solve(n => -n);

    private long Solve(Func<long, long> order)
    {
        return Input.Lines
            .Select(long.Parse)
            .CountBy(n => n)
            .OrderByDescending(n => order(n.Value))
            .Take(3)
            .Aggregate(1L, (a, b) => a * b.Key);
    }
}
