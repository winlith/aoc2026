namespace aoc2026
{
    public class Day6 : IDay
    {
        private static Dictionary<int, HashSet<int>> createGraph(string input)
        {
            var graph = new Dictionary<int, HashSet<int>>();
            foreach (var line in input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                var halves = line.Split('-', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                var firstInt = int.Parse(halves[0]);
                foreach (var second in halves[1].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                {
                    var secondInt = int.Parse(second);
                    if (!graph.ContainsKey(firstInt))
                    {
                        graph[firstInt] = new HashSet<int>();
                    }
                    graph[firstInt].Add(secondInt);
                    if (!graph.ContainsKey(secondInt))
                    {
                        graph[secondInt] = new HashSet<int>();
                    }
                    graph[secondInt].Add(firstInt);
                }
            }
            return graph;
        }

        private static Dictionary<int, Dictionary<int, int>> computeDistances(Dictionary<int, HashSet<int>> graph)
        {
            var distances = new Dictionary<int, Dictionary<int, int>>();
            foreach (var start in graph.Keys)
            {
                var distance = new Dictionary<int, int>();
                var queue = new Queue<int>();
                queue.Enqueue(start);
                distance[start] = 0;
                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    foreach (var neighbor in graph[current])
                    {
                        if (!distance.ContainsKey(neighbor))
                        {
                            distance[neighbor] = distance[current] + 1;
                            queue.Enqueue(neighbor);
                        }
                    }
                }
                distances[start] = distance;
            }
            return distances;
        }

        private static (int x, int y) getCoords(int[,] grid, int point)
        {
            int len = grid.GetLength(0);
            for (int i = 0; i < len; i++)
            {
                for (int j = 0; j < len; j++)
                {
                    if (grid[i, j] == point)
                    {
                        return (i, j);
                    }
                }
            }
            return (-1, -1);
        }

        private static int[,] rotateGrid(int[,] grid)
        {
            int len = grid.GetLength(0);
            int[,] newGrid = new int[len, len];
            for (int i = 0; i < len; i++)
            {
                for (int j = 0; j < len; j++)
                {
                    newGrid[j, len - 1 - i] = grid[i, j];
                }
            }
            return newGrid;
        }

        private static int[,] flipGrid(int[,] grid)
        {
            int len = grid.GetLength(0);
            int[,] newGrid = new int[len, len];
            for (int i = 0; i < len; i++)
            {
                for (int j = 0; j < len; j++)
                {
                    newGrid[i, len - 1 - j] = grid[i, j];
                }
            }
            return newGrid;
        }

        private static bool gridCheck(int[,] grid)
        {
            var pref1 = (47, 30);
            var pref2 = (29, 59);
            var pref3 = (56, 35);
            var point1 = getCoords(grid, 1);
            var point2 = getCoords(grid, 2);
            var point3 = getCoords(grid, 3);
            return point1.x - point2.x == pref1.Item1 - pref2.Item1 && point1.y - point2.y == pref1.Item2 - pref2.Item2 &&
                   point1.x - point3.x == pref1.Item1 - pref3.Item1 && point1.y - point3.y == pref1.Item2 - pref3.Item2 &&
                     point2.x - point3.x == pref2.Item1 - pref3.Item1 && point2.y - point3.y == pref2.Item2 - pref3.Item2;
        }

        public string PartI(string input)
        {
            var graph = createGraph(input);
            var distances = computeDistances(graph);

            var sumsOfDistances = new Dictionary<int, int>();
            foreach (var number in distances.Keys)
            {
                sumsOfDistances[number] = distances[number].Values.Sum();
            }

            return sumsOfDistances.OrderBy(kvp => kvp.Value).First().Key.ToString();
        }

        public string PartII(string input)
        {
            var graph = createGraph(input);
            var distances = computeDistances(graph);

            var corners = graph.Keys.Where(k => graph[k].Count == 2).ToList();
            var edges = graph.Keys.Where(k => graph[k].Count == 3).ToList();
            var inners = graph.Keys.Where(k => graph[k].Count == 4).ToList();

            int len, cornerTL, cornerTR, cornerBL, cornerBR;
            if (distances[corners[0]][corners[1]] < distances[corners[0]][corners[2]])
            {
                len = distances[corners[0]][corners[1]] + 1;
                cornerTL = corners[0];
                cornerTR = corners[1];
                cornerBR = corners[2];
                cornerBL = corners[3];
            }
            else if (distances[corners[0]][corners[1]] > distances[corners[0]][corners[2]])
            {
                len = distances[corners[0]][corners[2]] + 1;
                cornerTL = corners[0];
                cornerTR = corners[2];
                cornerBR = corners[1];
                cornerBL = corners[3];
            }
            else if (distances[corners[0]][corners[1]] < distances[corners[0]][corners[3]])
            {
                len = distances[corners[0]][corners[1]] + 1;
                cornerTL = corners[0];
                cornerTR = corners[1];
                cornerBR = corners[3];
                cornerBL = corners[2];
            }
            else
            {
                len = distances[corners[0]][corners[3]] + 1;
                cornerTL = corners[0];
                cornerTR = corners[3];
                cornerBR = corners[1];
                cornerBL = corners[2];
            }

            var grid = new int[len, len];
            grid[0, 0] = cornerTL;
            grid[len - 1, 0] = cornerTR;
            grid[0, len - 1] = cornerBL;
            grid[len - 1, len - 1] = cornerBR;

            for (int i = 1; i < len - 1; i++)
            {
                grid[i, 0] = edges.Single(e => distances[cornerTL][e] == i && distances[cornerTR][e] == len - 1 - i);
                grid[i, len - 1] = edges.Single(e => distances[cornerBL][e] == i && distances[cornerBR][e] == len - 1 - i);
                grid[0, i] = edges.Single(e => distances[cornerTL][e] == i && distances[cornerBL][e] == len - 1 - i);
                grid[len - 1, i] = edges.Single(e => distances[cornerTR][e] == i && distances[cornerBR][e] == len - 1 - i);
            }

            for (int y = 1; y < len - 1; y++)
            {
                for (int x = 1; x < len - 1; x++)
                {
                    var point = inners.Single(e => distances[grid[x - 1, y]][e] == 1 && distances[grid[x, y - 1]][e] == 1);
                    inners.Remove(point);
                    grid[x, y] = point;
                }
            }

            for (int i = 0; i < 3; i++)
            {
                if (gridCheck(grid))
                    break;
                grid = rotateGrid(grid);
            }
            if (!gridCheck(grid))
            {
                grid = flipGrid(grid);
                for (int i = 0; i < 3; i++)
                {
                    if (gridCheck(grid))
                        break;
                    grid = rotateGrid(grid);
                }
            }

            var point1 = getCoords(grid, 1);
            var offset = (47 - point1.x, 30 - point1.y);
            var point2026 = getCoords(grid, 2026);
            var finalPoint = (point2026.x + offset.Item1, point2026.y + offset.Item2);
            return $"{finalPoint.Item1},{finalPoint.Item2}";
        }
    }
}
