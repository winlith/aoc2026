using System.Text.RegularExpressions;
using Microsoft.Z3;

namespace aoc2026
{
    public class Day7 : IDay
    {
        private enum PointType
        {
            Absolute,
            Relative,
            Between
        }

        private class Point
        {
            public required string Name;
            public PointType Type;
            public (int x, int y) Coords;
            public string? Dep1;
            public string? Dep2;

            public static Point Parse(string line)
            {
                var atRegex = new Regex(@"^([A-Z]+) is at (\d+),(\d+)$");
                var fromRegex = new Regex(@"^([A-Z]+) is ([+-])(\d+),([+-])(\d+) from ([A-Z]+)$");
                var betweenRegex = new Regex(@"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$");

                if (atRegex.IsMatch(line))
                {
                    var match = atRegex.Match(line);
                    return new Point
                    {
                        Name = match.Groups[1].Value,
                        Type = PointType.Absolute,
                        Coords = (int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value))
                    };
                }
                else if (fromRegex.IsMatch(line))
                {
                    var match = fromRegex.Match(line);
                    return new Point
                    {
                        Name = match.Groups[1].Value,
                        Type = PointType.Relative,
                        Coords = ((match.Groups[2].Value == "+" ? 1 : -1) * int.Parse(match.Groups[3].Value),
                                  (match.Groups[4].Value == "+" ? 1 : -1) * int.Parse(match.Groups[5].Value)),
                        Dep1 = match.Groups[6].Value
                    };
                }
                else if (betweenRegex.IsMatch(line))
                {
                    var match = betweenRegex.Match(line);
                    return new Point
                    {
                        Name = match.Groups[1].Value,
                        Type = PointType.Between,
                        Dep1 = match.Groups[2].Value,
                        Dep2 = match.Groups[3].Value
                    };
                }
                else
                {
                    throw new ArgumentException($"Invalid point definition: {line}");
                }
            }
        }

        private static (int x, int y) ResolvePointEasy(string pointName, Dictionary<string, (int x, int y)> knownPoints, List<Point> points)
        {
            if (knownPoints.ContainsKey(pointName))
            {
                return knownPoints[pointName];
            }

            var point = points.Single(p => p.Name == pointName);

            if (point.Type == PointType.Relative)
            {
                var depCoords = ResolvePointEasy(point.Dep1!, knownPoints, points);
                var resolvedCoords = (depCoords.x + point.Coords.x, depCoords.y + point.Coords.y);
                knownPoints[pointName] = resolvedCoords;
                return resolvedCoords;
            }
            else if (point.Type == PointType.Between)
            {
                var dep1Coords = ResolvePointEasy(point.Dep1!, knownPoints, points);
                var dep2Coords = ResolvePointEasy(point.Dep2!, knownPoints, points);
                var resolvedCoords = ((dep1Coords.x + dep2Coords.x) / 2, (dep1Coords.y + dep2Coords.y) / 2);
                knownPoints[pointName] = resolvedCoords;
                return resolvedCoords;
            }
            else
            {
                throw new InvalidOperationException($"Cannot resolve point {pointName} of type {point.Type}");
            }
        }

        private static (int x, int y) ResolvePointZ3(string pointName, List<Point> points)
        {
            using var ctx = new Context();
            var solver = ctx.MkSolver();

            var vars = new Dictionary<string, (ArithExpr x, ArithExpr y)>();
            (ArithExpr x, ArithExpr y) getVar(string name) =>
                vars.TryGetValue(name, out var v) ? v : vars[name] = (ctx.MkRealConst(name + "_x"), ctx.MkRealConst(name + "_y"));
            var two = ctx.MkReal(2);

            foreach (var p in points)
            {
                var a = getVar(p.Name);
                switch (p.Type)
                {
                    case PointType.Absolute: // A = coords
                        solver.Add(ctx.MkEq(a.x, ctx.MkReal(p.Coords.x)), ctx.MkEq(a.y, ctx.MkReal(p.Coords.y)));
                        break;
                    case PointType.Relative: // A = B + delta
                        var b = getVar(p.Dep1!);
                        solver.Add(ctx.MkEq(a.x, ctx.MkAdd(b.x, ctx.MkReal(p.Coords.x))),
                                   ctx.MkEq(a.y, ctx.MkAdd(b.y, ctx.MkReal(p.Coords.y))));
                        break;
                    case PointType.Between: // A = (B+C)/2 => 2A = B + C
                        var bb = getVar(p.Dep1!);
                        var c = getVar(p.Dep2!);
                        solver.Add(ctx.MkEq(ctx.MkMul(two, a.x), ctx.MkAdd(bb.x, c.x)),
                                   ctx.MkEq(ctx.MkMul(two, a.y), ctx.MkAdd(bb.y, c.y)));
                        break;
                }
            }

            var status = solver.Check();
            if (status != Status.SATISFIABLE)
                throw new InvalidOperationException($"Solver returned {status}: {solver.ReasonUnknown}");

            var point = getVar(pointName);
            var x = int.Parse(solver.Model.Eval(point.x, true).ToString());
            var y = int.Parse(solver.Model.Eval(point.y, true).ToString());

            return (x, y);
        }

        public string PartI(string input)
        {
            var points = input.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(Point.Parse).ToList();
            var knownPoints = points.Where(p => p.Type == PointType.Absolute).ToDictionary(p => p.Name, p => p.Coords);
            var shovel = ResolvePointEasy("SHOVEL", knownPoints, points);
            return $"{shovel.x},{shovel.y}";
        }

        public string PartII(string input)
        {
            var points = input.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(Point.Parse).ToList();
            var x = ResolvePointZ3("X", points);
            return $"{x.x},{x.y}";
        }

    }
}
