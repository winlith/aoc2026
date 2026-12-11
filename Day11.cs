
namespace aoc2026
{
    public class Day11 : IDay
    {
        private struct Range
        {
            public long Min { get; set; }
            public long Max { get; set; }

            public Range(long min, long max)
            {
                if (min > max)
                {
                    throw new ArgumentException("Min cannot be greater than Max");
                }
                Min = min;
                Max = max;
            }

            public bool Contains(long value)
            {
                return value >= Min && value <= Max;
            }

            public ulong Count()
            {
                return (ulong)(Max - Min + 1);
            }

            public static Range operator +(Range r, long value)
            {
                return new Range(r.Min + value, r.Max + value);
            }

            public static Range operator -(Range r, long value)
            {
                return new Range(r.Min - value, r.Max - value);
            }

            public static Range operator -(long value, Range r)
            {
                return new Range(value - r.Max, value - r.Min);
            }

            public Range? Merge(Range other)
            {
                if (this.Max + 1L < other.Min || this.Min > other.Max + 1L)
                {
                    return null;
                }
                return new Range(Math.Min(this.Min, other.Min), Math.Max(this.Max, other.Max));
            }
        }

        private enum Check
        {
            GreaterThan,
            LessThan
        }

        private struct Condition
        {
            public Check Check { get; set; }
            public long Value { get; set; }
        }

        private enum Operation
        {
            Add,
            Subtract
        }

        private class Instruction
        {
            private Operation operation;
            private long value;
            private Condition? condition;

            public Instruction(string asm)
            {
                var parts = asm.Split(" if ");
                if (parts.Length == 2)
                {
                    var conditionParts = parts[1].Split(" ");
                    condition = new Condition
                    {
                        Check = conditionParts[1] == ">" ? Check.GreaterThan : Check.LessThan,
                        Value = long.Parse(conditionParts[2])
                    };
                }
                var instructionParts = parts[0].Split(" ");
                operation = instructionParts[3] == "+" ? Operation.Add : Operation.Subtract;
                value = long.Parse(instructionParts[operation == Operation.Add ? 4 : 2]);
            }

            private bool SatisfiesCondition(long acc)
            {
                if (!condition.HasValue) return true;
                switch (condition.Value.Check)
                {
                    case Check.GreaterThan:
                        return acc > condition.Value.Value;
                    case Check.LessThan:
                        return acc < condition.Value.Value;
                    default:
                        throw new InvalidOperationException("Unknown check type");
                }
            }

            public void Execute(ref long acc)
            {
                if (!SatisfiesCondition(acc))
                {
                    return;
                }

                switch (operation)
                {
                    case Operation.Add:
                        acc += value;
                        break;
                    case Operation.Subtract:
                        acc = value - acc;
                        break;
                }
            }

            public void ReverseExecute(ref List<Range> accs)
            {
                var newAccs = new List<Range>();
                var candidates = new List<Range>();

                foreach (var acc in accs)
                {
                    switch (operation)
                    {
                        case Operation.Add:
                            candidates.Add(acc - value);
                            break;
                        case Operation.Subtract:
                            candidates.Add(value - acc);
                            break;
                    }
                }

                if (condition.HasValue)
                {
                    foreach (var acc in accs)
                    {
                        if (!SatisfiesCondition(acc.Min) && !SatisfiesCondition(acc.Max))
                        {
                            newAccs.Add(acc);
                            continue;
                        }
                        else if (SatisfiesCondition(acc.Min) && SatisfiesCondition(acc.Max))
                        {
                            continue;
                        }
                        else
                        {
                            switch (condition.Value.Check)
                            {
                                case Check.GreaterThan:
                                    newAccs.Add(new Range(acc.Min, condition.Value.Value));
                                    break;
                                case Check.LessThan:
                                    newAccs.Add(new Range(condition.Value.Value, acc.Max));
                                    break;
                            }
                        }
                    }

                    foreach (var candidate in candidates)
                    {
                        if (!SatisfiesCondition(candidate.Min) && !SatisfiesCondition(candidate.Max))
                        {
                            continue;
                        }
                        else if (SatisfiesCondition(candidate.Min) && SatisfiesCondition(candidate.Max))
                        {
                            newAccs.Add(candidate);
                            continue;
                        }
                        else
                        {
                            switch (condition.Value.Check)
                            {
                                case Check.GreaterThan:
                                    newAccs.Add(new Range(condition.Value.Value + 1, candidate.Max));
                                    break;
                                case Check.LessThan:
                                    newAccs.Add(new Range(candidate.Min, condition.Value.Value - 1));
                                    break;
                            }
                        }
                    }
                }
                else
                {
                    newAccs.AddRange(candidates);
                }

                accs = new List<Range>();
                foreach (var r in newAccs.OrderBy(r => r.Min))
                {
                    var merged = accs.Count > 0 ? accs.Last().Merge(r) : null;
                    if (merged.HasValue) accs[accs.Count - 1] = merged.Value;
                    else accs.Add(r);
                }
            }
        }

        public string PartI(string input)
        {
            long acc = 2026;
            var program = new List<Instruction>();
            foreach (var line in input.Split("\n", StringSplitOptions.RemoveEmptyEntries))
            {
                program.Add(new Instruction(line));
            }
            foreach (var instruction in program)
            {
                instruction.Execute(ref acc);
            }
            return acc.ToString();
        }

        public string PartII(string input)
        {
            var program = new List<Instruction>();
            foreach (var line in input.Split("\n", StringSplitOptions.RemoveEmptyEntries))
            {
                program.Add(new Instruction(line));
            }
            program.Reverse();
            var accs = new List<Range> { new Range(2026, 2026) };
            foreach (var instruction in program)
            {
                instruction.ReverseExecute(ref accs);
            }
            return accs.Select(r => r.Count()).Aggregate(0uL, (a, v) => a + v).ToString();
        }
    }
}
