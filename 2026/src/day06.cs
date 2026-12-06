using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day06;

public class Solution() : SolutionBase(6, "Obscured Airfield")
{
    private static readonly Func<Vec2, Vec2>[] GridTransforms =
    [
        p => new Vec2(p.X, p.Y),
        p => new Vec2(-p.X, p.Y),
        p => new Vec2(p.X, -p.Y),
        p => new Vec2(-p.X, -p.Y),
        p => new Vec2(p.Y, p.X),
        p => new Vec2(-p.Y, p.X),
        p => new Vec2(p.Y, -p.X),
        p => new Vec2(-p.Y, -p.X)
    ];

    public override object? SolveFirst()
    {
        Dictionary<int, HashSet<int>> graph = ParseGraph();
        while(graph.Count > 1)
        {
            HashSet<int> outer = [.. graph.Where(n => n.Value.Count <= 3).Select(n => n.Key)];
            foreach(int point in outer)
            {
                graph.Remove(point);
            }
            foreach(HashSet<int> connected in graph.Values)
            {
                connected.RemoveWhere(outer.Contains);
            }
        }
        return graph.First().Key;
    }

    public override object? SolveSecond()
    {
        const int TargetNode = 2026;
        Vec2 ref1 = new Vec2(47, 30);
        Vec2 ref2 = new Vec2(29, 59);
        Vec2 ref3 = new Vec2(56, 35);

        Dictionary<int, HashSet<int>> graph = ParseGraph();
        Dictionary<int, Vec2> grid = ReconstructGrid(graph);
        foreach(Func<Vec2, Vec2> transform in GridTransforms)
        {
            Vec2 offset = ref1 - transform(grid[1]);
            if(transform(grid[2]) + offset == ref2 && transform(grid[3]) + offset == ref3)
            {
                Vec2 pos = transform(grid[TargetNode]) + offset;
                return $"{pos.X},{pos.Y}";
            }
        }
        return null;
    }

    private static Dictionary<int, Vec2> ReconstructGrid(Dictionary<int, HashSet<int>> graph)
    {
        int edgeSize = (int)Math.Sqrt(graph.Count) - 1;
        int[] corners = [.. graph.Where(n => n.Value.Count == 2).Select(n => n.Key)];

        int a = corners[0];
        Dictionary<int, int> aDst = Bfs(graph, a);

        int b = corners.First(n => aDst[n] == edgeSize);
        Dictionary<int, int> bDst = Bfs(graph, b);

        return graph.Keys.ToDictionary(n => n, point =>
        {
            int x = (aDst[point] - bDst[point] + edgeSize) / 2;
            int y = aDst[point] - x;
            return new Vec2(x, y);
        });
    }

    private static Dictionary<int, int> Bfs(Dictionary<int, HashSet<int>> graph, int start)
    {
        Dictionary<int, int> dst = new Dictionary<int, int>(graph.Count);
        dst[start] = 0;
        Queue<int> open = new Queue<int>([start]);
        while(open.TryDequeue(out int curr))
        {
            int currDst = dst[curr];
            foreach(int next in graph[curr])
            {
                if(dst.TryAdd(next, currDst + 1))
                {
                    open.Enqueue(next);
                }
            }
        }
        return dst;
    }

    private Dictionary<int, HashSet<int>> ParseGraph()
    {
        Dictionary<int, HashSet<int>> graph = new Dictionary<int, HashSet<int>>();
        foreach(string line in Input.Lines)
        {
            int[] connected = [.. line.Split('-', ',').Select(int.Parse)];
            int node = connected[0];
            graph.TryAdd(node, new HashSet<int>());
            foreach(int other in connected.Skip(1))
            {
                graph[node].Add(other);
                graph.TryAdd(other, new HashSet<int>());
                graph[other].Add(node);
            }
        }
        return graph;
    }

    private readonly record struct Vec2(int X, int Y)
    {
        public static Vec2 operator +(Vec2 a, Vec2 b) => new Vec2(a.X + b.X, a.Y + b.Y);
        public static Vec2 operator -(Vec2 a, Vec2 b) => new Vec2(a.X - b.X, a.Y - b.Y);
    }
}
