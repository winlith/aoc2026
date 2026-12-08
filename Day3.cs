namespace aoc2026
{
    public class Day3 : IDay
    {
        private static List<(int, int)> getPairs(string line)
        {
            var pairs = new List<(int, int)>();
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '.')
                {
                    continue;
                }
                for (int j = i + 1; j < line.Length; j++)
                {
                    if (line[j] == '.')
                    {
                        continue;
                    }
                    pairs.Add((i, j));
                }
            }
            return pairs;
        }

        public struct Point
        {
            public int X { get; set; }
            public int Y { get; set; }

            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }
        }

        private static List<(Point, Point)> getAllPairs(List<string> lines)
        {
            var points = new List<Point>();
            for (int y = 0; y < lines.Count; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    if (lines[y][x] == '#')
                    {
                        points.Add(new Point(x, y));
                    }
                }
            }

            var allPairs = new List<(Point, Point)>();
            for (int i = 0; i < points.Count; i++)
            {
                for (int j = i + 1; j < points.Count; j++)
                {
                    allPairs.Add((points[i], points[j]));
                }
            }

            return allPairs;
        }

        public string PartI(string input)
        {
            var lines = input.Split("\n").Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
            var pairList = new List<List<(int, int)>>();
            foreach (var line in lines)
            {
                pairList.Add(getPairs(line));
            }

            var squares = 0;
            for (int y = 0; y < pairList.Count - 1; y++)
            {
                foreach (var pair in pairList[y])
                {
                    var diff = pair.Item2 - pair.Item1;
                    if (y + diff < pairList.Count && pairList[y + diff].Contains((pair.Item1, pair.Item2)))
                    {
                        squares++;
                    }
                }
            }

            return squares.ToString();
        }

        public string PartII(string input)
        {
            var lines = input.Split("\n").Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
            var squares = new List<List<Point>>();
            var pairs = getAllPairs(lines);
            foreach (var pair in pairs)
            {
                var p1 = pair.Item1;
                var p2 = pair.Item2;

                var dx = p2.X - p1.X;
                var dy = p2.Y - p1.Y;

                var x3 = p1.X - dy;
                var y3 = p1.Y + dx;

                var x4 = p2.X - dy;
                var y4 = p2.Y + dx;


                if (y3 < lines.Count && x3 < lines[0].Length && y4 < lines.Count && x4 < lines[0].Length
                        && y3 >= 0 && x3 >= 0 && y4 >= 0 && x4 >= 0
                        && lines[y3][x3] == '#' && lines[y4][x4] == '#')
                {
                    var p3 = new Point(x3, y3);
                    var p4 = new Point(x4, y4);
                    if (p1.Equals(p3) || p1.Equals(p4) || p2.Equals(p3) || p2.Equals(p4))
                    {
                        continue;
                    }
                    if (squares.Any(s => s.Contains(p1) && s.Contains(p2) && s.Contains(p3) && s.Contains(p4)))
                    {
                        continue;
                    }
                    squares.Add(new List<Point> { p1, p2, p3, p4 });
                }
            }

            return squares.Count.ToString();
        }
    }
}
