namespace AdventOfCode.Days;

[Day(2026, 2)]
public class Day02 : BaseDay
{
    public override string PartOne(string input)
    {
        var distances = BuildTable();
        var pos = 'r';
        var program = input.Trim();
        var distance = 0;

        while (program.Length > 0)
        {
            var next = program[0];
            distance += distances[(pos, next)];
            pos = next;
            program = program[1..];
        }

        return distance.ToString();
    }

    private Dictionary<(char a, char b), int> BuildTable()
    {
        var result = new Dictionary<(char a, char b), int>();

        result.Add(('r', 'o'), 1);
        result.Add(('r', 'y'), 2);
        result.Add(('r', 'g'), 3);
        result.Add(('r', 'b'), 4);
        result.Add(('r', 'v'), 5);
        result.Add(('r', 'r'), 6);

        result.Add(('o', 'y'), 1);
        result.Add(('o', 'g'), 2);
        result.Add(('o', 'b'), 3);
        result.Add(('o', 'v'), 4);
        result.Add(('o', 'r'), 5);
        result.Add(('o', 'o'), 6);

        result.Add(('y', 'g'), 1);
        result.Add(('y', 'b'), 2);
        result.Add(('y', 'v'), 3);
        result.Add(('y', 'r'), 4);
        result.Add(('y', 'o'), 5);
        result.Add(('y', 'y'), 6);

        result.Add(('g', 'b'), 1);
        result.Add(('g', 'v'), 2);
        result.Add(('g', 'r'), 3);
        result.Add(('g', 'o'), 4);
        result.Add(('g', 'y'), 5);
        result.Add(('g', 'g'), 6);

        result.Add(('b', 'v'), 1);
        result.Add(('b', 'r'), 2);
        result.Add(('b', 'o'), 3);
        result.Add(('b', 'y'), 4);
        result.Add(('b', 'g'), 5);
        result.Add(('b', 'b'), 6);

        result.Add(('v', 'r'), 1);
        result.Add(('v', 'o'), 2);
        result.Add(('v', 'y'), 3);
        result.Add(('v', 'g'), 4);
        result.Add(('v', 'b'), 5);
        result.Add(('v', 'v'), 6);

        return result;
    }

    public override string PartTwo(string input)
    {
        var counts = CountWaypoints(input);

        var result = counts['r'] * 6;
        var pos = 'r';

        var distance = CalcWaypoints(counts, pos, 'v');
        if (distance > 0)
        {
            result += distance;
            pos = 'v';
        }

        distance = CalcWaypoints(counts, pos, 'b');
        if (distance > 0)
        {
            result += distance;
            pos = 'b';
        }

        distance = CalcWaypoints(counts, pos, 'g');
        if (distance > 0)
        {
            result += distance;
            pos = 'g';
        }

        distance = CalcWaypoints(counts, pos, 'y');
        if (distance > 0)
        {
            result += distance;
            pos = 'y';
        }

        distance = CalcWaypoints(counts, pos, 'o');
        if (distance > 0)
        {
            result += distance;
            pos = 'o';
        }

        return result.ToString();
    }

    private Dictionary<char, int> CountWaypoints(string input)
    {
        var result = new Dictionary<char, int>();
        input.ForEach(c => result.SafeIncrement(c));

        return result;
    }

    private int CalcWaypoints(Dictionary<char, int> counts, char start, char waypoint)
    {
        var distance = 0;

        if (counts.ContainsKey(waypoint) && counts[waypoint] > 0)
        {
            distance += BuildTable()[(start, waypoint)];

            if (counts[waypoint] > 1)
            {
                distance += (counts[waypoint] - 1) * 6;
            }
        }

        return distance;
    }
}
