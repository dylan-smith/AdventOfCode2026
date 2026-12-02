namespace AdventOfCode.Days;

[Day(2026, 2)]
public class Day02 : BaseDay
{
    private readonly Dictionary<(char a, char b), int> _distances = BuildDistanceTable();

    public override string PartOne(string input)
    {
        var pos = 0;
        var program = input.Trim();
        var current = 'r';
        var distance = 0;

        while (pos < program.Length)
        {
            var next = program[pos];
            distance += _distances[(current, next)];
            current = next;
            pos++;
        }

        return distance.ToString();
    }

    private static Dictionary<(char a, char b), int> BuildDistanceTable()
    {
        var map = "roygbvroygbv";
        var colors = new List<char> { 'r', 'o', 'y', 'g', 'b', 'v' };
        var result = new Dictionary<(char a, char b), int>();

        foreach (var a in colors)
        {
            var indexA = map.IndexOf(a);

            foreach (var b in colors)
            {
                var indexB = map.IndexOf(b, indexA + 1);

                result.Add((a, b), indexB - indexA);
            }
        }

        return result;
    }

    public override string PartTwo(string input)
    {
        var counts = CountColorsInProgram(input.Trim());
        var current = 'r';
        var result = 0;

        while (counts.Count != 0)
        {
            var nextColor = counts.WithMax(count => _distances[(current, count.Key)]);
            result += CalcDistance(current, nextColor.Key, nextColor.Value);
            current = nextColor.Key;
            counts.Remove(current);
        }

        return result.ToString();
    }

    private Dictionary<char, int> CountColorsInProgram(string input)
    {
        var result = new Dictionary<char, int>();
        input.ForEach(c => result.SafeIncrement(c));

        return result;
    }

    private int CalcDistance(char start, char waypoint, int count)
    {
        var distance = 0;

        if (count > 0)
        {
            distance += _distances[(start, waypoint)];

            if (count > 1)
            {
                distance += (count - 1) * 6;
            }
        }

        return distance;
    }
}
