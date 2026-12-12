using System.Text.RegularExpressions;
using Infrastructure;

namespace Day7;

public static partial class Solver
{
    public static string SolvePart1(string[] input)
    {
        var definitions = input
            .Select(ParseLine)
            .GroupBy(e => e.Name)
            .ToDictionary(g => g.Key, g => g.ToList());

        var coordinates = CalculateCoordinates(definitions, "SHOVEL");

        return $"{coordinates.x},{coordinates.y}";
    }
    
    // public static string SolvePart2(string[] input)
    // {
    //     var definitions = input
    //         .Select(ParseLine)
    //         .GroupBy(e => e.Name)
    //         .ToDictionary(g => g.Key, g => g.ToList());
    //
    //     var coordinates = CalculateCoordinates(definitions, "X");
    //
    //     return $"{coordinates.x},{coordinates.y}";
    // }

    private static (int x, int y) CalculateCoordinates(
        Dictionary<string, List<PointDefinition>> definitions,
        string name)
    {
        if (!definitions.TryGetValue(name, out var points))
        {
            throw new Exception($"Point not found: {name}");
        }
        var errors = new List<string>();

        foreach (var point in points)
        {
            Console.WriteLine($"Trying {name}: {point.Operation}");
            try
            {
                switch (point.Operation)
                {
                    case Operation.At:
                        return (point.X!.Value, point.Y!.Value);

                    case Operation.From:
                    {
                        var reference = CalculateCoordinates(
                            definitions, point.Reference!);

                        return (
                            reference.x + point.X!.Value,
                            reference.y + point.Y!.Value
                        );
                    }

                    case Operation.Between:
                    {
                        var first = CalculateCoordinates(
                            definitions, point.Reference!);

                        var second = CalculateCoordinates(
                            definitions, point.SecondReference!);

                        return (
                            (first.x + second.x) / 2,
                            (first.y + second.y) / 2
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add($"{point.Name}: {ex.Message}");
            }
        }

        throw new Exception(
            $"Cannot resolve point: {name}\n" +
            string.Join("\n", errors)
        );
    }
    
    public static IEnumerable<string> SearchForLines(string[] lines, string name)
    {
        return lines.Where(e =>
            e.StartsWith($"{name} is ", StringComparison.Ordinal));
    }

    public static PointDefinition ParseLine(string line)
    {
        var match = Regexes.At().Match(line);

        if (match.Success)
        {
            return new PointDefinition(
                match.Groups["name"].Value,
                Operation.At,
                int.Parse(match.Groups["x"].Value),
                int.Parse(match.Groups["y"].Value)
            );
        }

        match = Regexes.From().Match(line);

        if (match.Success)
        {
            return new PointDefinition(
                match.Groups["name"].Value,
                Operation.From,
                int.Parse(match.Groups["x"].Value),
                int.Parse(match.Groups["y"].Value),
                match.Groups["ref"].Value
            );
        }

        match = Regexes.Between().Match(line);

        if (match.Success)
        {
            return new PointDefinition(
                match.Groups["name"].Value,
                Operation.Between,
                Reference: match.Groups["ref1"].Value,
                SecondReference: match.Groups["ref2"].Value
            );
        }

        throw new Exception($"Unknown line: {line}");
    }
}