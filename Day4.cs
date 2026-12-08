namespace aoc2026
{
    public class Day4 : IDay
    {
        private static int getProgramLength(string line)
        {
            var progLength = 0;
            var foundLength = false;
            for (int i = 1; i <= line.Length; i++) // i = length
            {
                progLength = i;
                foundLength = true;
                var program = new string('?', i);
                for (int j = 0; j < line.Length; j++)
                {
                    if (line[j] == '?') continue;
                    if (program[j % i] == '?') program = program.ReplaceAt(j % i, line[j]);
                    else if (program[j % i] != line[j])
                    {
                        foundLength = false;
                        break;
                    }
                }
                if (foundLength)
                {
                    break;
                }
            }
            return progLength;
        }

        public string PartI(string input)
        {
            var result = 0;
            foreach (var line in input.Split('\n').Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                var progLength = getProgramLength(line);
                result += progLength;
            }
            return result.ToString();
        }

        public string PartII(string input)
        {
            var newInput = input.Replace("\n", "");
            return getProgramLength(newInput).ToString();
        }
    }
}
