using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day02;

public class Solution() : SolutionBase(2, "Fulminating Farmland")
{
    private const string Sequence = "roygbv";

    public override object? SolveFirst()
    {
        return Input.Raw.Aggregate((curr: Sequence[0], dst: 0), (state, next) => (next, state.dst + Move(state.curr, next))).dst;
    }

    public override object? SolveSecond()
    {
        int[] remaining = [.. Sequence.Select(n => Input.Raw.Count(n))];
        return Input.Raw.Aggregate((curr: 0, dst: 0), (state, next) => 
        {
            for(int k = Sequence.Length; ; k--)
            {
                int target = (state.curr + k) % Sequence.Length;
                if(remaining[target] > 0)
                {
                    remaining[target]--;
                    return (target, state.dst + k);
                }
            }
        }).dst;
    }

    private static int Move(char start, char end)
    {
        int delta = Sequence.IndexOf(end) - Sequence.IndexOf(start);
        return delta + (delta <= 0 ? Sequence.Length : 0);
    }
}
