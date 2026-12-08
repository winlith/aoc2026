namespace aoc2026
{
    public class Day8 : IDay
    {
        private static char getCharAtIndex(string seed, long index)
        {
            var pos = index;
            while (seed.Length < pos)
            {
                long n = 0L;
                while ((long)seed.Length + n * (n + 1L) / 2L < pos)
                {
                    n++;
                }
                var prevLen = (long)seed.Length + n * (n - 1L) / 2L;
                pos = n * 2L - (pos - prevLen);
            }
            return seed[(int)pos - 1];
        }

        public string PartI(string input)
        {
            var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var seed = lines[0].Substring(6);
            var start = int.Parse(lines[1].Substring(16));
            var length = int.Parse(lines[2].Substring(17));

            var extendedSeed = seed;
            for (int i = 0; extendedSeed.Length < start + length; i++)
            {
                extendedSeed += new string(extendedSeed.Substring(i, i + 1).ToCharArray().Reverse().ToArray());
            }
            return extendedSeed.Substring(start - 1, length);
        }

        public string PartII(string input)
        {
            var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var seed = lines[0].Substring(6);
            var start = long.Parse(lines[1].Substring(16)) + 100000000000000L;
            var length = int.Parse(lines[2].Substring(17));

            string password = "";
            for (long i = start; i < start + length; i++)
            {
                password += getCharAtIndex(seed, i);
            }
            return password;
        }
    }
}
