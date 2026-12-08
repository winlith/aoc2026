namespace aoc2026
{
    public class Day5 : IDay
    {
        private enum ButtonType
        {
            Appender,
            Multiplier,
            Divider,
            Replacer,
            Octal,
            Backspace
        }

        private class Button
        {
            public ButtonType Type;
            public char? Value1;
            public char? Value2;

            public static Button FromString(string buttonString)
            {
                var len = buttonString.Length;
                if (buttonString == "[oct]")
                {
                    return new Button
                    {
                        Type = ButtonType.Octal
                    };
                }
                else if (buttonString == "[bksp]")
                {
                    return new Button
                    {
                        Type = ButtonType.Backspace
                    };
                }
                else if (len == 3)
                {
                    return new Button
                    {
                        Type = ButtonType.Appender,
                        Value1 = buttonString[1]
                    };
                }
                else if (len == 4)
                {
                    return new Button
                    {
                        Type = buttonString[1] switch
                        {
                            '*' => ButtonType.Multiplier,
                            '/' => ButtonType.Divider,
                            _ => throw new ArgumentException($"Invalid button type: {buttonString[0]}")
                        },
                        Value1 = buttonString[2]
                    };
                }
                else if (len == 6)
                {
                    return new Button
                    {
                        Type = ButtonType.Replacer,
                        Value1 = buttonString[1],
                        Value2 = buttonString[4]
                    };
                }
                else
                {
                    throw new ArgumentException($"Invalid button string: {buttonString}, length: {len}");
                }
            }

            public void ProcessButton(ref string display)
            {
                if (string.IsNullOrEmpty(display))
                    throw new ArgumentException("Input cannot be null or empty.");
                if (display.Length > 4)
                    throw new ArgumentException("Input cannot be longer than 4 characters.");
                var input = display;
                switch (Type)
                {
                    case ButtonType.Appender:
                        if (!Value1.HasValue)
                            throw new ArgumentException("Appender button requires a value.");
                        input += Value1;
                        break;
                    case ButtonType.Multiplier:
                        if (!Value1.HasValue)
                            throw new ArgumentException("Multiplier button requires a value.");
                        input = (int.Parse(input) * (Value1 - '0')).ToString();
                        break;
                    case ButtonType.Divider:
                        if (!Value1.HasValue)
                            throw new ArgumentException("Divider button requires a value.");
                        input = (int.Parse(input) / (Value1 - '0')).ToString();
                        break;
                    case ButtonType.Replacer:
                        if (!Value1.HasValue || !Value2.HasValue)
                            throw new ArgumentException("Replacer button requires two values.");
                        input = input.Replace((char)Value1, (char)Value2); // Example replacement
                        break;
                    case ButtonType.Octal:
                        input = Convert.ToString(Convert.ToInt32(input, 10), 8);
                        break;
                    case ButtonType.Backspace:
                        if (input.Length == 1)
                            input = "0";
                        else
                            input = input.Substring(0, input.Length - 1);
                        break;
                }
                if (input != null && input.Length <= 4) display = input;
            }
        }

        private static List<List<Button>> GenerateSequences(List<Button> buttons, int maxLength)
        {
            var sequences = new List<List<Button>>();
            GenerateSequencesRecursive(buttons, new List<Button>(), maxLength, sequences);
            return sequences;
        }

        private static void GenerateSequencesRecursive(List<Button> buttons, List<Button> currentSequence, int maxLength, List<List<Button>> sequences)
        {
            if (currentSequence.Count > 0)
            {
                sequences.Add(new List<Button>(currentSequence));
            }

            if (currentSequence.Count == maxLength)
            {
                return;
            }

            foreach (var button in buttons)
            {
                currentSequence.Add(button);
                GenerateSequencesRecursive(buttons, currentSequence, maxLength, sequences);
                currentSequence.RemoveAt(currentSequence.Count - 1);
            }
        }

        public string PartI(string input)
        {
            var buttons = input.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                               .Select(Button.FromString)
                               .ToList();

            var results = new HashSet<int>();
            var sequences = GenerateSequences(buttons, 3);
            foreach (var sequence in sequences)
            {
                string display = "0";
                foreach (var button in sequence)
                {
                    button.ProcessButton(ref display);
                }
                results.Add(int.Parse(display));
            }

            return results.Sum().ToString();
        }

        public string PartII(string input)
        {
            var buttons = input.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                               .Select(Button.FromString)
                               .ToList();

            var results = new HashSet<int>();
            var queue = new Queue<int>();

            results.Add(0);
            queue.Enqueue(0);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                foreach (var button in buttons)
                {
                    string display = current.ToString();
                    button.ProcessButton(ref display);
                    int next = int.Parse(display);

                    if (results.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            return results.Sum().ToString();
        }
    }
}
