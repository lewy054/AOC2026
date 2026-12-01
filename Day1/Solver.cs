namespace Day1;

public static class Solver
{
    public static int SolvePart1(int[] input)
    {
        var result = input.GroupBy(e => e).OrderByDescending(g => g.Count())
            .Take(3)
            .Select(e=> e.Key)
            .Aggregate((a, b) => a * b);
        return result;
    }

    public static int SolvePart2(int[] input)
    {
        var result2 = input.GroupBy(e => e).OrderBy(g => g.Count())
            .Take(3)
            .Select(e=> e.Key)
            .Aggregate((a, b) => a * b);
        return result2;
    }
}