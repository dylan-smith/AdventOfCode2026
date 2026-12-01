namespace AdventOfCode.Days;

[Day(2026, 1)]
public class Day01 : BaseDay
{
    public override string PartOne(string input)
    {
        var dict = new Dictionary<int, int>();
        input.Integers().ForEach(i => dict.SafeIncrement(i));

        var result = dict.OrderByDescending(x => x.Value)
                         .Take(3)
                         .Select(x => x.Key)
                         .Multiply();

        return result.ToString();
    }

    public override string PartTwo(string input)
    {
        var dict = new Dictionary<int, int>();
        input.Integers().ForEach(i => dict.SafeIncrement(i));

        var result = dict.OrderBy(x => x.Value)
                         .Take(3)
                         .Select(x => x.Key)
                         .Multiply();

        return result.ToString();
    }
}
