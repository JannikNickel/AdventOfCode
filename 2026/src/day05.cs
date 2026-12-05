using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day05;

public class Solution() : SolutionBase(5, "Rhythmic Factory")
{
    public override object? SolveFirst()
    {
        Instruction[] instructions = [.. ParseInstructions()];
        HashSet<int> numbers = new HashSet<int>();
        foreach(Instruction i0 in instructions)
        {
            int n0 = ExecInstruction(0, i0);
            foreach(Instruction i1 in instructions)
            {
                int n1 = ExecInstruction(n0, i1);
                foreach(Instruction i2 in instructions)
                {
                    numbers.Add(ExecInstruction(n1, i2));
                }
            }
        }
        return numbers.Sum();
    }

    public override object? SolveSecond()
    {
        Instruction[] instructions = [.. ParseInstructions()];
        Queue<int> open = new Queue<int>([0]);
        HashSet<int> closed = new HashSet<int>([0]);
        while(open.Count > 0)
        {
            int curr = open.Dequeue();
            foreach(Instruction instr in instructions)
            {
                int next = ExecInstruction(curr, instr);
                if(next <= 9999 && closed.Add(next))
                {
                    open.Enqueue(next);
                }
            }
        }
        return closed.Sum();
    }

    private static int ExecInstruction(int curr, Instruction instruction) => instruction switch
    {
        Imm imm => curr * 10 + imm.Digit,
        Mul mul => curr * mul.Digit,
        Div div => curr / div.Digit,
        Rep rep => int.Parse(curr.ToString().Replace(rep.From, rep.To)),
        Oct => int.Parse(Convert.ToString(curr, 8)),
        Bksp => curr / 10
    };

    private IEnumerable<Instruction> ParseInstructions()
    {
        foreach(string token in Input.Raw.Split(' '))
        {
            yield return token switch
            {
                ['[', >= '0' and <= '9' and char c, ']'] => new Imm(c - '0'),
                ['[', '*', >= '0' and <= '9' and char c, ']'] => new Mul(c - '0'),
                ['[', '/', >= '0' and <= '9' and char c, ']'] => new Div(c - '0'),
                ['[', char from, '-', '>', char to, ']'] => new Rep(from, to),
                "[oct]" => new Oct(),
                "[bksp]" => new Bksp(),
                _ => throw new FormatException()
            };
        }
    }

    private readonly record struct Imm(int Digit);
    private readonly record struct Mul(int Digit);
    private readonly record struct Div(int Digit);
    private readonly record struct Rep(char From, char To);
    private readonly record struct Oct();
    private readonly record struct Bksp();

    private readonly union Instruction(Imm, Mul, Div, Rep, Oct, Bksp);
}
