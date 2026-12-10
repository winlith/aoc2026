using AStarNet;
using AStarNet.Heuristics;
using AStarNet.Maps;

namespace aoc2026
{
    public class Day10 : IDay
    {
        private enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }

        private sealed class NodeMap : INodeMap
        {
            public List<int> Robots = new List<int>();
            public List<int> Shelters = new List<int>();

            public int Width { get; private set; }
            public int Height { get; private set; }

            private Dictionary<int, int[]> connections = new Dictionary<int, int[]>();

            public NodeMap(string mapString)
            {
                var lines = mapString.Split("\n", StringSplitOptions.RemoveEmptyEntries);
                for (int y = 0; y < lines.Length; y++)
                {
                    for (int x = 0; x < lines[y].Length; x++)
                    {
                        if (lines[y][x] == '#')
                        {
                            continue;
                        }
                        else
                        {
                            var id = y * lines[0].Length + x;

                            var connectionList = new List<int>();
                            if (x > 0 && lines[y][x - 1] != '#')
                            {
                                connectionList.Add(id - 1);
                            }
                            if (x < lines[y].Length - 1 && lines[y][x + 1] != '#')
                            {
                                connectionList.Add(id + 1);
                            }
                            if (y > 0 && lines[y - 1][x] != '#')
                            {
                                connectionList.Add(id - lines[0].Length);
                            }
                            if (y < lines.Length - 1 && lines[y + 1][x] != '#')
                            {
                                connectionList.Add(id + lines[0].Length);
                            }
                            connections[id] = connectionList.ToArray();

                            if (lines[y][x] == '@')
                            {
                                Robots.Add(id);
                            }
                            else if (lines[y][x] == 'S')
                            {
                                Shelters.Add(id);
                            }
                        }
                    }
                }
                Width = lines[0].Length;
                Height = lines.Length;
            }

            public bool ContainsNode(int nodeId)
            {
                return connections.ContainsKey(nodeId);
            }

            public IEnumerable<PathConnection>? GetConnections(int nodeId)
            {
                if (connections.TryGetValue(nodeId, out var connectedNodes))
                {
                    return connectedNodes.Select(n => new PathConnection(n, 1));
                }
                return null;
            }

            private (int x, int y) GetCoordinates(int nodeId)
            {
                int x = nodeId % Width;
                int y = nodeId / Width;
                return (x, y);
            }

            private int GetNodeId(int x, int y)
            {
                return y * Width + x;
            }

            private NodeMap(NodeMap other, List<int> robots)
            {
                connections = other.connections;
                Shelters = other.Shelters;
                Width = other.Width;
                Height = other.Height;
                Robots = robots;
            }

            public NodeMap? MoveRobots(Direction dir)
            {
                int offset = dir switch
                {
                    Direction.Up => -Width,
                    Direction.Down => Width,
                    Direction.Left => -1,
                    _ => 1
                };

                var moved = Robots.Select(r => connections.ContainsKey(r + offset) ? r + offset : r).ToList();
                return moved.SequenceEqual(Robots) ? null : new NodeMap(this, moved);
            }

            public NodeMap Solved() => new NodeMap(this, Shelters);
        }

        private sealed class StateNodeMap : INodeMap
        {
            private Dictionary<int, NodeMap> stateMap = new Dictionary<int, NodeMap>();
            private Dictionary<string, int> ids = new Dictionary<string, int>();

            public NodeMap GetState(int nodeId)
            {
                return stateMap[nodeId];
            }

            public bool ContainsNode(int nodeId)
            {
                return stateMap.ContainsKey(nodeId);
            }

            public int Register(NodeMap map)
            {
                var key = string.Join(",", map.Robots.Order());
                if (!ids.TryGetValue(key, out var id))
                {
                    id = ids.Count;
                    ids[key] = id;
                    stateMap[id] = map;
                }
                return id;
            }

            public IEnumerable<PathConnection>? GetConnections(int nodeId)
            {
                if (stateMap.TryGetValue(nodeId, out var nodeMap))
                {
                    var connections = new List<PathConnection>();
                    foreach (Direction dir in Enum.GetValues(typeof(Direction)))
                    {
                        var newNodeMap = nodeMap.MoveRobots(dir);
                        if (newNodeMap != null)
                        {
                            connections.Add(new PathConnection(Register(newNodeMap), 1));
                        }
                    }
                    return connections;
                }
                return null;
            }

        }

        private sealed class ShelterHeuristic : IHeuristicProvider
        {
            private StateNodeMap states;
            private NodeMap map;
            private PathFinder pathFinder;
            private Dictionary<int, double> cache = new Dictionary<int, double>();

            public ShelterHeuristic(StateNodeMap states, NodeMap map)
            {
                this.states = states;
                this.map = map;
                pathFinder = new PathFinder(map);
            }

            public double GetHeuristic(int fromNodeId, int toNodeId)
            {
                return states.GetState(fromNodeId).Robots.Max(DistanceToShelter);
            }

            private double DistanceToShelter(int cell)
            {
                if (!cache.TryGetValue(cell, out var distance))
                {
                    distance = map.Shelters
                        .Select(s => pathFinder.FindPath(cell, s))
                        .Where(p => !p.IsEmpty)
                        .Min(p => p.Cost);
                    cache[cell] = distance;
                }
                return distance;
            }
        }

        public string PartI(string input)
        {
            string[] mapStrings = input.Split("\n\n");

            var results = new List<long>();
            foreach (var map in mapStrings)
            {
                long sum = 0;
                var nodeMap = new NodeMap(map);
                foreach (var robot in nodeMap.Robots)
                {
                    var pathFinder = new PathFinder(nodeMap);
                    var minDistance = long.MaxValue;
                    foreach (var shelter in nodeMap.Shelters)
                    {
                        var path = pathFinder.FindPath(robot, shelter);
                        if (!path.IsEmpty)
                        {
                            minDistance = Math.Min(minDistance, (int)path.Cost);
                        }
                    }
                    sum += minDistance;
                }
                results.Add(sum);
            }
            return results.Aggregate(1L, (acc, x) => acc * x).ToString();
        }

        public string PartII(string input)
        {
            string[] mapStrings = input.Split("\n\n");

            var results = new List<long>();
            foreach (var map in mapStrings)
            {
                var start = new NodeMap(map);
                var states = new StateNodeMap();
                var startId = states.Register(start);
                var solved = states.Register(start.Solved());
                var pathFinder = new PathFinder(states, new ShelterHeuristic(states, start));
                var path = pathFinder.FindPath(startId, solved);
                if (!path.IsEmpty)
                {
                    results.Add((long)path.Cost);
                }
            }
            return results.Aggregate(1L, (acc, x) => acc * x).ToString();
        }
    }
}
