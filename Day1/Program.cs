using Infrastructure;

const string fileName = "input.txt";
var input = FileHelpers.GetFileContent(fileName).Select(int.Parse).ToList();

var result = input.GroupBy(e => e).OrderByDescending(g => g.Count())
    .Take(3)
    .Select(e=> e.Key)
    .Aggregate((a, b) => a * b);

Console.WriteLine($"Part 1: {result}");

var result2 = input.GroupBy(e => e).OrderBy(g => g.Count())
    .Take(3)
    .Select(e=> e.Key)
    .Aggregate((a, b) => a * b);

Console.WriteLine($"Part 2: {result2}");