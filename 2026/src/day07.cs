using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Day07;

public class Solution() : SolutionBase(7, "Lava Flows")
{
    public override object? SolveFirst()
    {
        (string name, LocationRule rule)[] rules = ParseLocations();
        Vec2 res = Solve(rules, "SHOVEL");
        return $"{res.X},{res.Y}";
    }

    public override object? SolveSecond()
    {
        (string name, LocationRule rule)[] rules = ParseLocations();
        Vec2 res = Solve(rules, "X");
        return $"{res.X},{res.Y}";
    }

    private static Vec2 Solve((string, LocationRule)[] rules, string target)
    {
        const string origin = "@origin";
        UnionFind positions = new UnionFind();

        // Scale coords by 2 for half integers
        foreach((string name, LocationRule rule) in rules)
        {
            _ = rule switch
            {
                Absolute abs => positions.Union(name, origin, abs.Position * 2),
                Relative rel => positions.Union(name, rel.From, rel.Offset * 2),
                _ => false
            };
        }

        bool changed;
        do
        {
            changed = false;

            Dictionary<(string rootA, string rootB), (string rootM, Vec2 rootDelta)> sharedEndpoints = [];
            Dictionary<(string rootM, string rootEnd), (string rootOther, Vec2 rootDelta)> sharedMidpointEndpoint = [];

            foreach((string name, LocationRule rule) in rules)
            {
                if(rule is not Between btw)
                {
                    continue;
                }

                (string rootM, Vec2 offM) = positions.Find(name);
                (string rootA, Vec2 offA) = positions.Find(btw.A);
                (string rootB, Vec2 offB) = positions.Find(btw.B);
                Vec2 rootDelta = offA + offB - offM * 2; // Midpoint relation in groups (2 * (rootM + offM) = (rootA + offA) + (rootB + offB))

                // Both ends in same group
                if(rootA == rootB)
                {
                    changed |= positions.Union(rootM, rootA, rootDelta / 2);
                    continue;
                }

                // Midpoint + one end in same group
                if(rootM == rootA)
                {
                    changed |= positions.Union(rootM, rootB, rootDelta);
                }
                if(rootM == rootB)
                {
                    changed |= positions.Union(rootM, rootA, rootDelta);
                }

                // Match rules with same endpoint groups
                // -> M is between A and B, X is between A and B => M == X
                {
                    (string, string) key = string.CompareOrdinal(rootA, rootB) < 0 ? (rootA, rootB) : (rootB, rootA);
                    if(sharedEndpoints.TryGetValue(key, out (string rootM, Vec2 rootDelta) prev))
                    {
                        changed |= positions.Union(rootM, prev.rootM, (rootDelta - prev.rootDelta) / 2);
                    }
                    else
                    {
                        sharedEndpoints[key] = (rootM, rootDelta);
                    }
                }

                // Match rules with same midpoint + endpoint groups
                // -> M is between A and B, M is between A and X => B == X
                for(int i = 0; i < 2; i++)
                {
                    (string end, string other) = i == 0 ? (rootA, rootB) : (rootB, rootA);
                    (string, string) key = (rootM, end);
                    if(sharedMidpointEndpoint.TryGetValue(key, out (string other, Vec2 rootDelta) prev))
                    {
                        changed |= positions.Union(other, prev.other, prev.rootDelta - rootDelta);
                    }
                    else
                    {
                        sharedMidpointEndpoint[key] = (other, rootDelta);
                    }
                }
            }
        }
        while(changed);

        (_, Vec2 targetOffset) = positions.Find(target);
        (_, Vec2 originOffset) = positions.Find(origin);
        return (targetOffset - originOffset) / 2;
    }

    private (string name, LocationRule rule)[] ParseLocations()
    {
        return [.. Input.Lines.Select<string, (string, LocationRule)>(line =>
        {
            return line.Split(' ', ',') switch
            {
                [string name, "is", "at", string x, string y] => (name, new Absolute(new Vec2(int.Parse(x), int.Parse(y)))),
                [string name, "is", string x, string y, "from", string from] => (name, new Relative(from, new Vec2(int.Parse(x), int.Parse(y)))),
                [string name, "is", "between", string a, "and", string b] => (name, new Between(a, b)),
                _ => throw new FormatException()
            };
        })];
    }

    private readonly record struct Vec2(int X, int Y)
    {
        public static Vec2 operator +(Vec2 a, Vec2 b) => new Vec2(a.X + b.X, a.Y + b.Y);
        public static Vec2 operator -(Vec2 a, Vec2 b) => new Vec2(a.X - b.X, a.Y - b.Y);
        public static Vec2 operator *(Vec2 a, int s) => new Vec2(a.X * s, a.Y * s);
        public static Vec2 operator /(Vec2 a, int s) => new Vec2(a.X / s, a.Y / s);
    }

    private readonly record struct Absolute(Vec2 Position);
    private readonly record struct Relative(string From, Vec2 Offset);
    private readonly record struct Between(string A, string B);
    private readonly union LocationRule(Absolute, Relative, Between);

    private class UnionFind
    {
        private readonly Dictionary<string, string> parents = [];
        private readonly Dictionary<string, Vec2> offsets = [];

        public (string root, Vec2 off) Find(string target)
        {
            if(!parents.TryGetValue(target, out string? parent))
            {
                parents[target] = target;
                offsets[target] = default;
                return (target, default);
            }

            if(parent == target)
            {
                return (target, default);
            }

            (string root, Vec2 rootOffset) = Find(parent);
            offsets[target] += rootOffset;
            parents[target] = root;

            return (root, offsets[target]);
        }

        public bool Union(string a, string b, Vec2 offset)
        {
            (string rootA, Vec2 offA) = Find(a);
            (string rootB, Vec2 offB) = Find(b);

            if(rootA == rootB)
            {
                return false;
            }

            Vec2 rootOffset = offB + offset - offA;
            parents[rootA] = rootB;
            offsets[rootA] = rootOffset;
            return true;
        }
    }
}
