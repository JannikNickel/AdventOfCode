using System.Linq;

namespace AdventOfCode2026.Day04;

public class Solution() : SolutionBase(4, "Perilous Pier")
{
    public override object? SolveFirst() => Input.Lines.Sum(SolveBarcode);
    public override object? SolveSecond() => SolveBarcode(string.Join("", Input.Lines));

    private static int SolveBarcode(string barcode)
    {
        pattern: for(int length = 1; length <= barcode.Length; length++)
        {
            for(int offset = 0; offset < length; offset++)
            {
                char expected = barcode[offset];
                for(int pos = offset + length; pos < barcode.Length; pos += length)
                {
                    if(barcode[pos] == '?')
                    {
                        continue;
                    }

                    if(expected != '?' && expected != barcode[pos])
                    {
                        continue pattern;
                    }

                    expected = barcode[pos];
                }
            }

            return length;
        }

        return 0;
    }
}
