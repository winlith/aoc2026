namespace aoc2026
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            bool runPartI = true;
            bool runPartII = true;

            if (args.Length < 1)
            {
                Console.WriteLine("Usage: aoc2026 <day> [part]");
                return;
            }

            var day = args[0];

            if (args.Length >= 2)
            {
                var part = args[1].ToLower();
                if (part == "i" || part == "1")
                {
                    runPartII = false;
                }
                else if (part == "ii" || part == "2")
                {
                    runPartI = false;
                }
            }

            var dayType = Type.GetType($"{typeof(Program).Namespace}.Day{day}");
            if (dayType == null)
            {
                Console.WriteLine($"Day {day} not found.");
                return;
            }

            var dayInstance = Activator.CreateInstance(dayType) as IDay;
            if (dayInstance == null)
            {
                Console.WriteLine($"Day {day} does not implement IDay.");
                return;
            }

            if (runPartI)
            {
                var part1Input = File.ReadAllText($"inputs/day{day}p1.txt");
                var partIResult = await dayInstance.PartI(part1Input);
                Console.WriteLine($"Part I:\n{partIResult}");
            }

            if (runPartII)
            {
                var part2Input = File.ReadAllText($"inputs/day{day}p2.txt");
                var partIIResult = await dayInstance.PartII(part2Input);
                Console.WriteLine($"Part II:\n{partIIResult}");
            }
        }
    }
}
