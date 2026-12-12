using Day7;
using Infrastructure;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day7Tests
{
    [Fact]
    public void Part1ShouldPass()
    {
        var input = FileHelpers.GetLines("Examples/day7.txt");
        Solver.SolvePart1(input).ShouldBe("10185,13797");
    }
}