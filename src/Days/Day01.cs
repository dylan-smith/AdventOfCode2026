namespace AdventOfCode.Days;

[Day(2026, 1)]
public class Day01 : BaseDay
{
    public override string PartOne(string input)
    {
        var numbers = input.Integers().ToList();
        var dict = new Dictionary<int, int>();

        foreach (var id in numbers)
        {
            dict.SafeIncrement(id);
        }

        var a = dict.OrderByDescending(x => x.Value).First().Key;
        dict.Remove(a);

        var b = dict.OrderByDescending(x => x.Value).First().Key;
        dict.Remove(b);

        var c = dict.OrderByDescending(x => x.Value).First().Key;
        dict.Remove(c);

        return (a * b * c).ToString();
    }

    public override string PartTwo(string input)
    {
        var numbers = input.Integers().ToList();
        var dict = new Dictionary<int, int>();

        foreach (var id in numbers)
        {
            dict.SafeIncrement(id);
        }

        var a = dict.OrderByDescending(x => x.Value).Last().Key;
        dict.Remove(a);

        var b = dict.OrderByDescending(x => x.Value).Last().Key;
        dict.Remove(b);

        var c = dict.OrderByDescending(x => x.Value).Last().Key;
        dict.Remove(c);

        return (a * b * c).ToString();
    }
}
