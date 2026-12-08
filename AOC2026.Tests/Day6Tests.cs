using Day6;
using Infrastructure;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day6Tests
{
    [Fact]
    public void Part1ShouldPass()
    {
        var input = FileHelpers.GetLines("Examples/day6.txt");
        Solver.SolvePart1(input).ShouldBe(6);
    }
}