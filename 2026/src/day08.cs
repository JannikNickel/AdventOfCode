using System;

namespace AdventOfCode2026.Day08;

public class Solution() : SolutionBase(8, "Word Pass")
{
    public override object? SolveFirst() => GenPassword(ParseInput());

    public override object? SolveSecond()
    {
        PassParams p = ParseInput();
        return GenPassword(p with { Start = p.Start + 100000000000000UL });
    }

    private static string GenPassword(PassParams passParams)
    {
        string result = "";
        for(ulong i = 0; i < passParams.Length; i++)
        {
            result += SolveChar(passParams.Start + i, passParams.Seed);
        }
        return result;
    }

    private static char SolveChar(ulong pos, string seed)
    {
        if(pos <= (ulong)seed.Length)
        {
            return seed[(int)pos - 1];
        }

        ulong step = 0;
        ulong endOfBlock = (ulong)seed.Length;
        while(endOfBlock < pos)
        {
            step++;
            endOfBlock += step;
        }

        ulong prevPos = step + (endOfBlock - pos);
        return SolveChar(prevPos, seed);
    }

    private PassParams ParseInput()
    {
        return new PassParams(Input.Lines[0]["Seed: ".Length..], ulong.Parse(Input.Lines[1]["Password start: ".Length..]), ulong.Parse(Input.Lines[2]["Password length: ".Length..]));
    }

    private record PassParams(string Seed, ulong Start, ulong Length);
}
