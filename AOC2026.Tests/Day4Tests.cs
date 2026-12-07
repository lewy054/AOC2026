using Day4;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day4Tests
{
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    [InlineData("?r?", 1)]
    [InlineData("yroy????", 3)]
    [InlineData("?r?r?r?r", 1)]
    public void Part1(string barCode, int shortestSequence)
    {
        Solver.GetShortestInstructionsCount(barCode).ShouldBe(shortestSequence);
    }
    
    [Theory]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16)]
    public void Part2(string barCode, int shortestSequence)
    {
        Solver.GetShortestInstructionsCount(barCode).ShouldBe(shortestSequence);
    }

}