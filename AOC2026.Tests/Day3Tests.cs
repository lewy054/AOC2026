using Day3;
using Infrastructure;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day3Tests
{
    [Theory]
    [InlineData("Examples/Day3/Part1/example1.txt", 1)]
    [InlineData("Examples/Day3/Part1/example2.txt", 1)]
    [InlineData("Examples/Day3/Part1/example3.txt", 1)]
    [InlineData("Examples/Day3/Part1/example4.txt", 1)]
    [InlineData("Examples/Day3/Part1/example5.txt", 2)]
    [InlineData("Examples/Day3/Part1/example6.txt", 2)]
    [InlineData("Examples/Day3/Part1/example7.txt", 2)]
    [InlineData("Examples/Day3/Part1/example8.txt", 2)]
    [InlineData("Examples/Day3/Part1/example9.txt", 5)]
    [InlineData("Examples/Day3/Part1/example10.txt", 30)]
    public void Part1(string fileName, int result)
    {
        var testInput = FileHelpers.GetLines(fileName);
        Solver.SolvePart1(testInput).ShouldBe(result);
    }
    
    [Theory]
    [InlineData("Examples/Day3/Part2/example1.txt", 1)]
    [InlineData("Examples/Day3/Part2/example2.txt", 1)]
    [InlineData("Examples/Day3/Part2/example3.txt", 1)]
    [InlineData("Examples/Day3/Part2/example4.txt", 1)]
    [InlineData("Examples/Day3/Part2/example5.txt", 6)]
    [InlineData("Examples/Day3/Part2/example6.txt", 6)]
    [InlineData("Examples/Day3/Part2/example7.txt", 5)]
    [InlineData("Examples/Day3/Part2/example8.txt", 196)]
    public void Part2(string fileName, int result)
    {
        var testInput = FileHelpers.GetLines(fileName);
        Solver.SolvePart2(testInput).ShouldBe(result);
    }
}