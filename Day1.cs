namespace aoc2026
{
    public class Day1 : IDay
    {
        private Dictionary<int, int> getOrderedOccurences(string input)
        {
            var ids = input.Split("\n").Where(x => !string.IsNullOrEmpty(x)).Select(x => int.Parse(x)).ToList();
            var occurences = new Dictionary<int, int>();
            foreach (var id in ids)
            {
                if (!occurences.ContainsKey(id))
                {
                    occurences[id] = 1;
                }
                else
                {
                    occurences[id]++;
                }
            }
            return occurences.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
        }

        public Task<string> PartI(string input)
        {
            var occurences = getOrderedOccurences(input);
            return Task.FromResult((occurences.Keys.ElementAt(0) * occurences.Keys.ElementAt(1) * occurences.Keys.ElementAt(2)).ToString());

        }

        public Task<string> PartII(string input)
        {
            var occurences = getOrderedOccurences(input);
            var count = occurences.Count;
            return Task.FromResult((occurences.Keys.ElementAt(count - 1) * occurences.Keys.ElementAt(count - 2) * occurences.Keys.ElementAt(count - 3)).ToString());
        }
    }
}
