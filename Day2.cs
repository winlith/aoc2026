namespace aoc2026
{
    public class Day2 : IDay
    {
        private string pattern = "roygbv";
        private string orderedPattern = "rvbgyo";

        private int getDistance(string program)
        {
            var currentIndex = 0;
            var distance = 0;
            foreach (var c in program)
            {
                if (!pattern.Contains(c))
                {
                    continue;
                }
                if (c == pattern[currentIndex])
                {
                    distance += 6;
                }
                else
                {
                    do
                    {
                        currentIndex++;
                        if (currentIndex >= pattern.Length)
                        {
                            currentIndex = 0;
                        }
                        distance++;
                    } while (c != pattern[currentIndex]);
                }
            }
            return distance;
        }

        public string PartI(string input)
        {
            return getDistance(input).ToString();
        }

        public string PartII(string input)
        {
            var letterCounts = new Dictionary<char, int>();
            foreach (var c in pattern)
            {
                var count = input.Where(x => x == c).Count();
                letterCounts.Add(c, count);
            }
            string newProgram = "";
            foreach (var c in orderedPattern)
            {
                newProgram += new string(c, letterCounts[c]);
            }
            return getDistance(newProgram).ToString();
        }
    }
}
