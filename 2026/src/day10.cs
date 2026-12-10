using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day10;

public class Solution() : SolutionBase(10, "Icy Expanse")
{
    private static readonly Vec2[] directions = [new Vec2(-1, 0), new Vec2(0, -1), new Vec2(1, 0), new Vec2(0, 1)];

    public override object? SolveFirst()
        => ParseRegions().Aggregate(1L, (product, region) => product * SolveRegion(region));
    public override object? SolveSecond()
        => ParseRegions().Aggregate(1L, (product, region) => product * SolveRegion(region, true));

    private static int SolveRegion(Dictionary<Vec2, char> region, bool broadcast = false)
    {
        Dictionary<Vec2, int> shelterDistances = CalcShelterDistances(region);

        int Heuristic(State state) => broadcast ? state.Robots.Max(n => shelterDistances[n]) : state.Robots.Sum(n => shelterDistances[n]);

        State initial = new State([.. region.Where(n => n.Value == '@').Select(n => n.Key)]);

        PriorityQueue<(State state, int steps), (int cost, int tie)> open = new PriorityQueue<(State state, int steps), (int cost, int tie)>();
        Dictionary<State, int> bestSteps = [];
        bestSteps[initial] = 0;
        open.Enqueue((initial, 0), (Heuristic(initial), 0));

        while(open.TryDequeue(out (State, int) curr, out _))
        {
            (State state, int steps) = curr;
            if(steps > bestSteps[state])
            {
                continue;
            }

            if(state.Robots.All(n => region[n] == 'S'))
            {
                return steps;
            }

            int nextSteps = steps + 1;
            foreach(State newState in GetNextStates(region, state, broadcast))
            {
                if(!bestSteps.TryGetValue(newState, out int best) || nextSteps < best)
                {
                    bestSteps[newState] = nextSteps;
                    open.Enqueue((newState, nextSteps), (nextSteps + Heuristic(newState), -nextSteps));
                }
            }
        }

        throw new Exception();
    }

    private static Dictionary<Vec2, int> CalcShelterDistances(Dictionary<Vec2, char> region)
    {
        Dictionary<Vec2, int> distances = region.Where(n => n.Value == 'S').ToDictionary(n => n.Key, _ => 0);
        Queue<Vec2> open = new Queue<Vec2>(distances.Keys);

        while(open.TryDequeue(out Vec2 currPos))
        {
            int distance = distances[currPos] + 1;
            foreach(Vec2 dir in directions)
            {
                Vec2 pos = currPos + dir;
                if(IsWalkable(region, pos) && distances.TryAdd(pos, distance))
                {
                    open.Enqueue(pos);
                }
            }
        }
        return distances;
    }

    private static IEnumerable<State> GetNextStates(Dictionary<Vec2, char> region, State state, bool broadcast)
        => broadcast ? GetBroadcastStates(region, state) : GetIndividualStates(region, state);

    private static IEnumerable<State> GetIndividualStates(Dictionary<Vec2, char> region, State state)
    {
        for(int i = 0; i < state.Robots.Count; i++)
        {
            Vec2 robot = state.Robots[i];
            if(region[robot] != 'S')
            {
                foreach(Vec2 dir in directions)
                {
                    Vec2 pos = robot + dir;
                    if(IsWalkable(region, pos) && !state.Robots.Contains(pos))
                    {
                        yield return state.Move(i, pos);
                    }
                }
            }
        }
    }

    private static IEnumerable<State> GetBroadcastStates(Dictionary<Vec2, char> region, State state)
    {
        foreach(Vec2 dir in directions)
        {
            Vec2[] positions = [.. state.Robots.OrderByDescending(n => Vec2.Dot(n, dir))];
            for(int i = 0; i < positions.Length; i++)
            {
                Vec2 pos = positions[i] + dir;
                if(IsWalkable(region, pos) && !positions.Contains(pos))
                {
                    positions[i] = pos;
                }
            }
            yield return new State(positions);
        }
    }

    private static bool IsWalkable(Dictionary<Vec2, char> region, Vec2 pos)
        => region.TryGetValue(pos, out char tile) && tile != '#';

    private IEnumerable<Dictionary<Vec2, char>> ParseRegions()
    {
        int start = 0;
        for(int i = 0; i <= Input.Lines.Length; i++)
        {
            if(i == Input.Lines.Length || string.IsNullOrEmpty(Input.Lines[i]))
            {
                if(i > start)
                {
                    yield return ParseRegion(Input.Lines[start..i]);
                }
                start = i + 1;
            }
        }
    }

    private Dictionary<Vec2, char> ParseRegion(string[] lines)
        => lines.SelectMany((row, i) => row.Select((c, k) => (new Vec2(k, i), c)).Where(n => n.c != ' ')).ToDictionary(n => n.Item1, n => n.c);

    private readonly record struct Vec2(int X, int Y)
    {
        public static Vec2 operator +(Vec2 a, Vec2 b) => new Vec2(a.X + b.X, a.Y + b.Y);
        public static Vec2 operator -(Vec2 a, Vec2 b) => new Vec2(a.X - b.X, a.Y - b.Y);
        public static int Dot(Vec2 a, Vec2 b) => a.X * b.X + a.Y * b.Y;
    }

    private readonly record struct State
    {
        private readonly Vec2[] robots;

        public IReadOnlyList<Vec2> Robots => robots ?? [];

        public State(Vec2[] robots)
            => this.robots = [.. robots.OrderBy(n => n.X).ThenBy(n => n.Y)];

        internal State Move(int index, Vec2 target)
        {
            Vec2[] copy = [.. robots];
            copy[index] = target;
            return new State(copy);
        }

        public bool Equals(State other)
            => robots.AsSpan().SequenceEqual(other.robots);

        public override int GetHashCode()
        {
            HashCode hc = new HashCode();
            foreach(Vec2 robot in robots.AsSpan())
            {
                hc.Add(robot);
            }
            return hc.ToHashCode();
        }
    }
}
