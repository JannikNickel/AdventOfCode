using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day12;

public class Solution() : SolutionBase(12, "Unfathomable Workshop")
{
    public override object? SolveFirst()
    {
        Dictionary<char, Room> rooms = ParseRooms();
        Dictionary<char, RoomSummary> summaries = rooms.ToDictionary(n => n.Key, n => SummarizeMundane(n.Value));

        const int expansions = 8;
        for(int i = 0; i <= expansions; i++)
        {
            Dictionary<char, RoomSummary> prev = summaries;
            summaries = rooms.ToDictionary(n => n.Key, n => SummarizeRecursive(n.Value, prev));
        }

        RoomSummary workshop = summaries['T'];
        return workshop.Graph.Where(n => n.Key.X == 0).SelectMany(n => n.Value).Where(n => n.To.X == workshop.Size - 1).Min(n => n.Cost);
    }

    public override object? SolveSecond()
    {
        // Day 12 only has 1 puzzle
        return null;
    }

    private static RoomSummary SummarizeMundane(Room room)
    {
        long size = room.MunMap.Keys.Max(n => n.X) + 1;
        Graph graph = new Graph();
        foreach((Vec2 pos, _) in room.MunMap.Where(n => n.Value == '.'))
        {
            graph[pos] = [];
        }

        graph.ConnectSeams(1);
        return Compress(graph, size);
    }

    private static RoomSummary SummarizeRecursive(Room room, Dictionary<char, RoomSummary> prev)
    {
        long childSize = prev.Values.First().Size;
        long templateSize = room.RecMap.Keys.Max(n => n.X) + 1;
        long size = templateSize * childSize;

        Graph graph = new Graph();
        foreach((Vec2 pos, char name) in room.RecMap)
        {
            RoomSummary child = prev[name];
            Vec2 off = pos * childSize;
            foreach((Vec2 node, List<Edge> edges) in child.Graph)
            {
                graph[node + off] = [.. edges.Select(n => new Edge(n.To + off, n.Cost))];
            }
        }

        graph.ConnectSeams(childSize);
        return Compress(graph, size);
    }

    private static RoomSummary Compress(Graph graph, long size)
    {
        Graph compressed = new Graph();
        foreach(Vec2 start in graph.Keys.Where(n => IsBoundary(n, size)))
        {
            List<Edge> edges = [.. Dijkstra(graph, start).Where(n => n.Key != start && IsBoundary(n.Key, size)).Select(n => new Edge(n.Key, n.Value))];
            if(edges.Count > 0 || IsCorner(start, size))
            {
                compressed[start] = edges;
            }
        }

        return new RoomSummary(size, compressed);
    }

    private static Dictionary<Vec2, long> Dijkstra(Graph graph, Vec2 start)
    {
        Dictionary<Vec2, long> distances = new Dictionary<Vec2, long> { [start] = 0 };
        PriorityQueue<Vec2, long> open = new PriorityQueue<Vec2, long>();
        open.Enqueue(start, 0);

        while(open.TryDequeue(out Vec2 curr, out long cost))
        {
            if(distances[curr] != cost)
            {
                continue;
            }

            foreach(Edge edge in graph[curr])
            {
                long nextCost = cost + edge.Cost;
                if(distances.TryGetValue(edge.To, out long oldCost) && oldCost <= nextCost)
                {
                    continue;
                }

                distances[edge.To] = nextCost;
                open.Enqueue(edge.To, nextCost);
            }
        }

        return distances;
    }

    private static bool IsBoundary(Vec2 pos, long size)
        => pos.X == 0 || pos.Y == 0 || pos.X == size - 1 || pos.Y == size - 1;

    private static bool IsCorner(Vec2 pos, long size)
        => (pos.X == 0 || pos.X == size - 1) && (pos.Y == 0 || pos.Y == size - 1);

    private Dictionary<char, Room> ParseRooms()
    {
        string[] lines = [.. Input.Lines.Where(n => !string.IsNullOrWhiteSpace(n))];
        int size = lines[1].Length;
        return lines.Chunk(1 + 2 * size).ToDictionary(n => n[0][6], n => new Room(ParseMap(n.Skip(1).Take(size)), ParseMap(n.Skip(1 + size))));
    }

    private Dictionary<Vec2, char> ParseMap(IEnumerable<string> lines)
        => lines.SelectMany((line, y) => line.Select((c, x) => (pos: new Vec2(x, y), c))).ToDictionary(n => n.pos, n => n.c);

    private class Graph : Dictionary<Vec2, List<Edge>>
    {
        public void TryConnect(Vec2 a, Vec2 b, long cost)
        {
            if(ContainsKey(b))
            {
                this[a].Add(new Edge(b, cost));
                this[b].Add(new Edge(a, cost));
            }
        }

        public void ConnectSeams(long tileSize)
        {
            foreach(Vec2 pos in Keys)
            {
                if(pos.X % tileSize == tileSize - 1)
                {
                    TryConnect(pos, pos + new Vec2(1, 0), 1);
                }

                if(pos.Y % tileSize == tileSize - 1)
                {
                    TryConnect(pos, pos + new Vec2(0, 1), 1);
                }
            }
        }
    }

    private record Room(Dictionary<Vec2, char> RecMap, Dictionary<Vec2, char> MunMap);
    private record RoomSummary(long Size, Graph Graph);
    private readonly record struct Edge(Vec2 To, long Cost);

    private readonly record struct Vec2(long X, long Y)
    {
        public static Vec2 operator +(Vec2 a, Vec2 b) => new Vec2(a.X + b.X, a.Y + b.Y);
        public static Vec2 operator *(Vec2 a, long s) => new Vec2(a.X * s, a.Y * s);
    }
}
