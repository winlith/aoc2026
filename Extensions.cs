namespace aoc2026
{
    public static class Extensions
    {
        public static string ReplaceAt(this string input, int index, char newChar)
        {
            if (input == null)
            {
                throw new ArgumentNullException("input");
            }
            char[] chars = input.ToCharArray();
            chars[index] = newChar;
            return new string(chars);
        }

        public static bool ElementsEqual<T>(this List<T> list1, List<T> list2)
        {
            return list1.Order().SequenceEqual(list2.Order());
        }
    }
}
