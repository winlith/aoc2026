namespace aoc2026
{
    public class Day9 : IDay
    {
        private class Trace
        {
            public char Type { get; set; }

            public bool ConnectsTop => Type == '.' || Type == '|' || Type == 'L' || Type == 'J';
            public bool ConnectsBottom => Type == '.' || Type == '|' || Type == '7' || Type == 'F';
            public bool ConnectsLeft => Type == '.' || Type == '-' || Type == '7' || Type == 'J';
            public bool ConnectsRight => Type == '.' || Type == '-' || Type == 'F' || Type == 'L';

            public Direction Connections => (ConnectsTop ? Direction.Top : 0) |
                                         (ConnectsBottom ? Direction.Bottom : 0) |
                                         (ConnectsLeft ? Direction.Left : 0) |
                                         (ConnectsRight ? Direction.Right : 0);

            public uint Time => Type switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 0
            };

            public Trace(char type)
            {
                if (!"#.|-F7JL".Contains(type))
                {
                    throw new ArgumentException($"Invalid trace type: {type}");
                }
                Type = type;
            }
        }

        private static Trace[,] ParsePcb(string input)
        {
            var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var pcb = new Trace[lines[0].Length, lines.Length];
            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    pcb[x, y] = new Trace(lines[y][x]);
                }
            }
            return pcb;
        }

        private enum Direction
        {
            Top = 1,
            Bottom = 2,
            Left = 4,
            Right = 8
        }

        private static Direction Opposite(Direction dir) => dir switch
        {
            Direction.Top => Direction.Bottom,
            Direction.Bottom => Direction.Top,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => throw new ArgumentException($"Invalid direction: {dir}")
        };

        private static List<char> GetCandidates(Trace[,] pcb, int x, int y)
        {
            var candidates = new Dictionary<char, Direction>
            {
                ['|'] = Direction.Top | Direction.Bottom,
                ['-'] = Direction.Left | Direction.Right,
                ['F'] = Direction.Bottom | Direction.Right,
                ['7'] = Direction.Bottom | Direction.Left,
                ['L'] = Direction.Top | Direction.Right,
                ['J'] = Direction.Top | Direction.Left
            };

            var directions = new[]
            {
                (dx: 0, dy: -1, val: Direction.Top),
                (dx: 0, dy: 1,  val: Direction.Bottom),
                (dx: -1, dy: 0, val: Direction.Left),
                (dx: 1, dy: 0,  val: Direction.Right)
            };

            Direction required = 0;
            Direction forbidden = 0;

            foreach (var dir in directions)
            {
                int nx = x + dir.dx;
                int ny = y + dir.dy;

                if (nx < 0 || nx >= pcb.GetLength(0) ||
                    ny < 0 || ny >= pcb.GetLength(1))
                {
                    forbidden |= dir.val;
                    continue;
                }

                var neighbor = pcb[nx, ny];

                if (neighbor.Type == '#')
                {
                    forbidden |= dir.val;
                    continue;
                }

                if (neighbor.Type == '.')
                    continue;

                bool connectsBack = dir.val switch
                {
                    Direction.Bottom => neighbor.ConnectsTop,
                    Direction.Top => neighbor.ConnectsBottom,
                    Direction.Right => neighbor.ConnectsLeft,
                    Direction.Left => neighbor.ConnectsRight,
                    _ => false
                };

                if (connectsBack)
                    required |= dir.val;
                else
                    forbidden |= dir.val;
            }

            return candidates.Where(c => (c.Value & required) == required && (c.Value & forbidden) == 0)
                .Select(c => c.Key).ToList();
        }

        private static char? PredictTrace(Trace[,] pcb, int x, int y)
        {
            var candidates = GetCandidates(pcb, x, y);
            return candidates.Count == 1 ? candidates[0] : (char?)null;
        }

        private static void FillPcbEasy(Trace[,] pcb)
        {
            var changed = true;
            while (changed)
            {
                changed = false;
                for (int y = 0; y < pcb.GetLength(1); y++)
                {
                    for (int x = 0; x < pcb.GetLength(0); x++)
                    {
                        if (pcb[x, y].Type == '.')
                        {
                            var trace = PredictTrace(pcb, x, y);
                            if (trace.HasValue)
                            {
                                pcb[x, y] = new Trace(trace.Value);
                                changed = true;
                            }
                        }
                    }
                }
            }
        }

        private static bool IsFullyFilled(Trace[,] pcb)
        {
            for (int y = 0; y < pcb.GetLength(1); y++)
            {
                for (int x = 0; x < pcb.GetLength(0); x++)
                {
                    if (pcb[x, y].Type == '.')
                        return false;
                }
            }
            return true;
        }

        private static (int x, int y, Direction dir)? NextTrace(Trace[,] pcb, int x, int y, Direction prevDir)
        {
            var nextDir = pcb[x, y].Connections & ~Opposite(prevDir);
            var delta = nextDir switch
            {
                Direction.Top => (0, -1),
                Direction.Bottom => (0, 1),
                Direction.Left => (-1, 0),
                Direction.Right => (1, 0),
                _ => throw new InvalidOperationException($"Invalid next direction: {nextDir}")
            };
            return (x + delta.Item1, y + delta.Item2, nextDir);
        }

        private static Direction GetInitialDirection(Trace trace)
        {
            return trace.Type switch
            {
                '|' => Direction.Bottom,
                '-' => Direction.Right,
                'F' => Direction.Right,
                '7' => Direction.Bottom,
                'L' => Direction.Right,
                'J' => Direction.Left,
                _ => throw new InvalidOperationException($"Invalid starting trace type: {trace.Type}")
            };
        }

        private static bool HasPrematureLoop(Trace[,] pcb)
        {
            var filled = new HashSet<(int x, int y)>();
            for (int y = 0; y < pcb.GetLength(1); y++)
            {
                for (int x = 0; x < pcb.GetLength(0); x++)
                {
                    if (pcb[x, y].Type != '#' && pcb[x, y].Type != '.')
                    {
                        filled.Add((x, y));
                    }
                }
            }

            var seen = new HashSet<(int x, int y)>();

            foreach (var start in filled)
            {
                if (seen.Contains(start))
                    continue;

                var current = start;
                var startTrace = pcb[start.x, start.y];
                Direction prevDir = Opposite(startTrace.Connections & ~GetInitialDirection(startTrace));

                for (int steps = 0; steps <= filled.Count; steps++)
                {
                    seen.Add(current);
                    var next = NextTrace(pcb, current.x, current.y, prevDir);

                    if (!next.HasValue || !filled.Contains((next.Value.x, next.Value.y)))
                        break;

                    current = (next.Value.x, next.Value.y);
                    prevDir = next.Value.dir;

                    if (current == start)
                        return true;
                }
            }
            return false;
        }

        private static bool IsSingleLoop(Trace[,] pcb)
        {
            int nonBlockCount = 0;
            for (int y = 0; y < pcb.GetLength(1); y++)
            {
                for (int x = 0; x < pcb.GetLength(0); x++)
                {
                    if (pcb[x, y].Type == '.')
                        throw new InvalidOperationException("PCB is not fully filled.");
                    else if (pcb[x, y].Type != '#')
                        nonBlockCount++;
                }
            }

            (int x, int y)? current = null;
            bool found = false;
            for (int y = 0; y < pcb.GetLength(1); y++)
            {
                for (int x = 0; x < pcb.GetLength(0); x++)
                {
                    if (pcb[x, y].Type != '#' && pcb[x, y].Type != '.')
                    {
                        current = (x, y);
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }
            if (!current.HasValue)
            {
                throw new InvalidOperationException("No starting point found in PCB.");
            }

            var visited = new HashSet<(int x, int y)>();

            var startTrace = pcb[current.Value.x, current.Value.y];
            Direction prevDir = Opposite(startTrace.Connections & ~GetInitialDirection(startTrace));
            while (true)
            {
                if (visited.Contains(current.Value))
                {
                    if (visited.Count == nonBlockCount)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }

                visited.Add(current.Value);
                var next = NextTrace(pcb, current.Value.x, current.Value.y, prevDir);

                if (!next.HasValue)
                {
                    return false;
                }

                prevDir = next.Value.dir;
                current = (next.Value.x, next.Value.y);
            }
        }

        private static (int x, int y) FindBestUnfilled(Trace[,] pcb)
        {
            var candidateRank = new Dictionary<(int x, int y), int>();
            for (int y = 0; y < pcb.GetLength(1); y++)
            {
                for (int x = 0; x < pcb.GetLength(0); x++)
                {
                    if (pcb[x, y].Type == '.')
                    {
                        var candidates = GetCandidates(pcb, x, y);
                        candidateRank[(x, y)] = candidates.Count;
                    }
                }
            }
            return candidateRank.OrderBy(kv => kv.Value).First().Key;
        }

        private static Trace[,]? FillPcbHard(Trace[,] pcb)
        {
            FillPcbEasy(pcb);
            if (IsFullyFilled(pcb))
            {
                if (IsSingleLoop(pcb))
                {
                    return pcb;
                }
                else
                {
                    return null;
                }
            }
            if (HasPrematureLoop(pcb))
            {
                return null;
            }

            var pos = FindBestUnfilled(pcb);
            var candidates = GetCandidates(pcb, pos.x, pos.y);
            foreach (var candidate in candidates)
            {
                var pcbCopy = (Trace[,])pcb.Clone();
                pcbCopy[pos.x, pos.y] = new Trace(candidate);
                var result = FillPcbHard(pcbCopy);
                if (result != null)
                {
                    return result;
                }
            }
            return null;
        }

        private static UInt64 CalculateTime(Trace[,] pcb)
        {
            UInt64 totalTime = 0;
            for (uint y = 0; y < pcb.GetLength(1); y++)
            {
                for (uint x = 0; x < pcb.GetLength(0); x++)
                {
                    totalTime += pcb[x, y].Time * (1 + y + x * 1000);
                }
            }
            return totalTime;
        }

        public string PartI(string input)
        {
            var pcb = ParsePcb(input);
            FillPcbEasy(pcb);
            return CalculateTime(pcb).ToString();
        }

        public string PartII(string input)
        {
            var pcb = ParsePcb(input);
            var solved = FillPcbHard(pcb) ?? throw new InvalidOperationException("No valid single-loop solution found.");
            return CalculateTime(solved).ToString();
        }
    }
}
