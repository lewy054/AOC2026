using Day1;
using Infrastructure;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day1Tests
{
    [Fact]
    public void Part1()
    {
        var testInput = FileHelpers.GetIntLines("Examples/day01.txt");
        Solver.SolvePart1(testInput).ShouldBe(186276);

    }

    [Fact]
    public void Part2()
    {
        var testInput = FileHelpers.GetIntLines("Examples/day01.txt");
        Solver.SolvePart2(testInput).ShouldBe(193050);

    }
}