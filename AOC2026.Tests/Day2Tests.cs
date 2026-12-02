using Day2;
using Infrastructure;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day2Tests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Part1(string plan, int totalDistance)
    {
        var solver = new Solver();
        solver.SolvePart1(plan).ShouldBe(totalDistance);

    }

    // [Fact]
    // public void Part2()
    // {
    //     var testInput = FileHelpers.GetIntLines("Examples/day02.txt");
    //     Solver.SolvePart2(testInput).ShouldBe(193050);
    //
    // }
}