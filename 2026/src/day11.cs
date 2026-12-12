using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day11;

public class Solution() : SolutionBase(11, "Sprawling Warehouse")
{
    public override object? SolveFirst()
    {
        long acc = 2026;
        foreach(Instruction instr in ParseInstructions())
        {
            if(instr.Condition?.Matches(acc) == false)
            {
                continue;
            }
            acc = instr.Operation switch
            {
                Operation.Add => acc + instr.Value,
                Operation.Sub => instr.Value - acc,
                _ => throw new InvalidOperationException()
            };
        }
        return acc;
    }

    public override object? SolveSecond()
    {
        List<Interval> possible = [new Interval(2026, 2026)];
        foreach(Instruction instr in ParseInstructions().Reverse())
        {
            List<Interval> prev = [];
            foreach(Interval acc in possible)
            {
                Interval before = instr.Operation switch
                {
                    Operation.Add => new Interval(acc.Min - instr.Value, acc.Max - instr.Value),
                    Operation.Sub => new Interval(instr.Value - acc.Max, instr.Value - acc.Min),
                    _ => acc
                };

                prev.AddRange(instr.Condition switch
                {
                    null => [before],
                    Condition(Comparison.LessThan, long n) =>
                    [
                        before with { Max = Math.Min(before.Max, n - 1) },
                        acc with { Min = Math.Max(acc.Min, n) }
                    ],
                    Condition(Comparison.GreaterThan, long n) => 
                    [
                        before with { Min = Math.Max(before.Min, n + 1) },
                        acc with { Max = Math.Min(acc.Max, n) }
                    ],
                    _ => throw new InvalidOperationException()
                });
            }
            possible = Interval.Merge(prev);
        }
        return possible.Sum(n => n.Count);
    }

    private IEnumerable<Instruction> ParseInstructions()
    {
        foreach(string line in Input.Lines)
        {
            (Operation op, string value, string[] rest) = line.Split(' ') switch
            {
                [_, _, "acc", "+", string n, .. string[] r] => (Operation.Add, n, r),
                [_, _, string n, "-", "acc", .. string[] r] => (Operation.Sub, n, r),
                _ => throw new FormatException()
            };
            yield return new Instruction(op, long.Parse(value), rest switch
            {
                [] => null,
                [_, _, "<", string n] => new Condition(Comparison.LessThan, long.Parse(n)),
                [_, _, ">", string n] => new Condition(Comparison.GreaterThan, long.Parse(n)),
                _ => throw new FormatException()
            });
        }
    }

    private enum Operation { Add, Sub };
    private enum Comparison { LessThan, GreaterThan };

    private readonly record struct Condition(Comparison Comp, long Value)
    {
        public bool Matches(long other) => Comp switch
        {
            Comparison.LessThan => other < Value,
            Comparison.GreaterThan => other > Value,
            _ => false
        };
    }

    private readonly record struct Instruction(Operation Operation, long Value, Condition? Condition = null);

    private readonly record struct Interval(long Min, long Max)
    {
        public long Count => Max - Min + 1;

        public static List<Interval> Merge(List<Interval> intervals)
        {
            List<Interval> merged = [];
            foreach(Interval r in intervals.Where(n => n.Min <= n.Max).OrderBy(n => n.Min))
            {
                if(merged.Count > 0 && r.Min <= merged[^1].Max + 1)
                {
                    merged[^1] = merged[^1] with { Max = Math.Max(merged[^1].Max, r.Max) };
                }
                else
                {
                    merged.Add(r);
                }
            }
            return merged;
        }
    }
}
