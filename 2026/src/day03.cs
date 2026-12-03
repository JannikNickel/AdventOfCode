using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day03;

public class Solution() : SolutionBase(3, "Foggy Forest")
{
    public override object? SolveFirst() => CountSquares(false);
    public override object? SolveSecond() => CountSquares(true);

    private int CountSquares(bool includeRotated)
    {
        int squares = 0;
        Map map = ParseMap();
        foreach(Vec2 from in map.Trees)
        {
            foreach(Vec2 to in map.Trees)
            {
                if(!(from < to))
                {
                    continue;
                }

                Vec2 dir = to - from;
                if((dir.X + dir.Y) % 2 != 0 || (!includeRotated && Math.Abs(dir.X) != Math.Abs(dir.Y)))
                {
                    continue;
                }

                Vec2 perp = new Vec2(-dir.Y, dir.X);
                Vec2 c0 = from + (dir + perp) / 2;
                Vec2 c1 = from + (dir - perp) / 2;
                if(from < c0 && from < c1 && map.Trees.Contains(c0) && map.Trees.Contains(c1))
                {
                    squares++;
                }
            }
        }
        return squares;
    }

    private Map ParseMap()
    {
        HashSet<Vec2> trees = [.. Input.Lines.SelectMany((row, i) => row.Select((c, k) => (c, k)).Where(n => n.c == '#').Select(n => new Vec2(n.k, i)))];
        return new Map(trees, Input.Lines[0].Length, Input.Lines.Length);
    }

    private record Map(HashSet<Vec2> Trees, int Width, int Height);

    private record struct Vec2(int X, int Y)
    {
        public static Vec2 operator +(Vec2 a, Vec2 b) => new Vec2(a.X + b.X, a.Y + b.Y);
        public static Vec2 operator -(Vec2 a, Vec2 b) => new Vec2(a.X - b.X, a.Y - b.Y);
        public static Vec2 operator /(Vec2 a, int s) => new Vec2(a.X / s, a.Y / s);
        public static bool operator <(Vec2 a, Vec2 b) => a.X < b.X || (a.X == b.X && a.Y < b.Y);
        public static bool operator >(Vec2 a, Vec2 b) => b < a;
    }
}
