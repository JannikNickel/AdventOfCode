using System;
using System.IO;

namespace AdventOfCode2026;

public class Input
{
    public string Raw { get; }
    public string[] Lines { get; }

    public Input(string file)
    {
        Raw = File.ReadAllText(file);
        Lines = Raw.Split(["\r\n", "\n"], StringSplitOptions.None);
    }
}
