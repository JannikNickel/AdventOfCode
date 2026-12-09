using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day09;

public class Solution() : SolutionBase(9, "Peaceful Parlor")
{
    private const int Left = 0b0001;
    private const int Up = 0b0010;
    private const int Right = 0b0100;
    private const int Down = 0b1000;
    private static readonly (int x, int y)[] offsets = [(-1, 0), (0, -1), (1, 0), (0, 1)];
    private static readonly char[] shapes = ['|', '-', 'F', '7', 'L', 'J'];

    public override object? SolveFirst() => new Map(Input) is Map map && PreSolve(map) ? CalcPrintTime(map) : null;
    public override object? SolveSecond() => Solve(new Map(Input)) is { } map ? CalcPrintTime(map) : null;

    private static Map? Solve(Map map)
    {
        if(!PreSolve(map) || !CanFormSingleLoop(map))
        {
            return null;
        }

        for(int x = 0; x < map.Width; x++)
        {
            for(int y = 0; y < map.Height; y++)
            {
                if(map[x, y] == '.')
                {
                    List<char> candidates = [];
                    DeduceShape(map, x, y, candidates);
                    foreach(char c in candidates)
                    {
                        Map clone = map.Clone();
                        clone[x, y] = c;
                        if(Solve(clone) is Map solution)
                        {
                            return solution;
                        }
                    }
                    return null;
                }
            }
        }

        return map;
    }

    private static bool PreSolve(Map map)
    {
        List<char> candidates = [];
        bool changed = true;
        while(changed)
        {
            changed = false;
            for(int x = 0; x < map.Width; x++)
            {
                for(int y = 0; y < map.Height; y++)
                {
                    if(map[x, y] != '.')
                    {
                        continue;
                    }

                    DeduceShape(map, x, y, candidates);
                    if(candidates.Count == 0)
                    {
                        return false;
                    }

                    if(candidates.Count == 1)
                    {
                        map[x, y] = candidates[0];
                        changed = true;
                    }
                }
            }
        }
        return true;
    }

    private static bool CanFormSingleLoop(Map map)
    {
        int totalTraces = map.Values.Count(n => n != '#');
        (int, int) start = map.Positions.FirstOrDefault(n => map[n.x, n.y] != '#');

        Queue<(int, int)> open = new Queue<(int, int)>();
        open.Enqueue(start);
        HashSet<(int, int)> closed = [start];

        while(open.TryDequeue(out (int x, int y) curr))
        {
            char cell = map[curr.x, curr.y];
            bool empty = cell == '.';
            int mask = GetConnectors(cell);
            for(int i = 0; i < offsets.Length; i++)
            {
                int dir = 1 << i;
                if((mask & dir) == 0)
                {
                    continue;
                }

                int opposite = 1 << ((i + 2) % 4);
                (int x, int y) neighbor = (curr.x + offsets[i].x, curr.y + offsets[i].y);
                if(!map.IsInBounds(neighbor.x, neighbor.y) || (GetConnectors(map[neighbor.x, neighbor.y]) & opposite) == 0)
                {
                    if(!empty)
                    {
                        return false;
                    }
                    continue;
                }

                if(closed.Add(neighbor))
                {
                    open.Enqueue(neighbor);
                }
            }
        }

        return closed.Count == totalTraces;
    }

    private static void DeduceShape(Map map, int x, int y, List<char> candidates)
    {
        int required = 0;
        int possible = 0;
        for(int i = 0; i < offsets.Length; i++)
        {
            int nx = x + offsets[i].x;
            int ny = y + offsets[i].y;
            if(!map.IsInBounds(nx, ny))
            {
                continue;
            }

            char neighbor = map[nx, ny];
            int direction = 1 << i;
            int opposite = 1 << ((i + 2) % 4);
            if((GetConnectors(neighbor) & opposite) == 0)
            {
                continue;
            }

            possible |= direction;
            if(neighbor != '.')
            {
                required |= direction;
            }
        }

        candidates.Clear();
        foreach(char candidate in shapes)
        {
            int mask = GetConnectors(candidate);
            if((mask & required) == required && (mask & possible) == mask)
            {
                candidates.Add(candidate);
            }
        }
    }

    private static int GetConnectors(char shape) => shape switch
    {
        '|' => Up | Down,
        '-' => Left | Right,
        'F' => Down | Right,
        '7' => Down | Left,
        'L' => Up | Right,
        'J' => Up | Left,
        '.' => Up | Down | Right | Left,
        _ => 0
    };

    private static long CalcPrintTime(Map map) => map.Positions.Sum(n => (1L + n.x * 1000L + n.y) * (map[n.x, n.y] switch
    {
        '|' => 2L,
        '-' => 3L,
        'F' => 5L,
        '7' => 7L,
        'L' => 11L,
        'J' => 13L,
        _ => 0L
    }));

    private class Map
    {
        private readonly char[] data;

        public int Width { get; }
        public int Height { get; }

        public IEnumerable<char> Values => data;
        public IEnumerable<(int x, int y)> Positions => Enumerable.Range(0, data.Length).Select(n => (n % Width, n / Width));

        public char this[int x, int y]
        {
            get => data[y * Width + x];
            set => data[y * Width + x] = value;
        }

        public Map(Input input)
        {
            Width = input.Lines[0].Length;
            Height = input.Lines.Length;
            data = string.Concat(input.Lines).ToCharArray();
        }

        private Map(char[] data, int width, int height)
        {
            this.data = data;
            Width = width;
            Height = height;
        }

        public bool IsInBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
        public Map Clone() => new Map((char[])data.Clone(), Width, Height);
    }
}
