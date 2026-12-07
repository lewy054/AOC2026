using Day5;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day5Tests
{
    [Theory]
    [InlineData("[9]", "[9]", 99)]
    [InlineData("[1]", "[2]", 12)]
    [InlineData("[0]", "[5]", 5)]
    [InlineData("[5]", "[0]", 50)]
    [InlineData("[9]", "[*2]", 18)]
    [InlineData("[9]", "[*11]", 99)]
    [InlineData("[0]", "[*11]", 0)]
    [InlineData("[118]", "[/7]", 16)]
    [InlineData("[100]", "[/3]", 33)]
    [InlineData("[9]", "[/2]", 4)]
    [InlineData("[5]", "[/10]", 0)]
    [InlineData("[101]", "[1->8]", 808)]
    [InlineData("[123]", "[2->9]", 193)]
    [InlineData("[111]", "[1->0]", 0)]
    [InlineData("[123]", "[3->7]", 127)]
    [InlineData("[123]", "[oct]", 173)]
    [InlineData("[64]", "[oct]", 100)]
    [InlineData("[0]", "[oct]", 0)]
    [InlineData("[26]", "[bksp]", 2)]
    [InlineData("[123]", "[bksp]", 12)]
    [InlineData("[9]", "[bksp]", 0)]
    [InlineData("[0]", "[bksp]", 0)]
    public void DoTwoOperations(string firstInput, string secondInput, int result)
    {
        var display = new Display();

        display.DoOperation(firstInput);
        display.DoOperation(secondInput);

        display.DisplayResult.ShouldBe(result);
    }

    [Theory]
    [InlineData("[12]", "[bksp]", "[3]", 13)]
    [InlineData("[12]", "[*2]", "[bksp]", 2)]
    [InlineData("[123]", "[oct]", "[bksp]", 17)]
    [InlineData("[101]", "[1->8]", "[bksp]", 80)]
    [InlineData("[9]", "[*11]", "[/3]", 33)]
    public void DoThreeOperations(string firstInput, string secondInput, string thirdInput, int result)
    {
        var display = new Display();

        display.DoOperation(firstInput);
        display.DoOperation(secondInput);
        display.DoOperation(thirdInput);

        display.DisplayResult.ShouldBe(result);
    }

    [Fact]
    public void DoFullOperation()
    {
        var solver = new Solver(["[9]", "[*9]", "[/2]", "[1->9]", "[oct]", "[bksp]", "[bksp]"]);
        var result = solver.SolvePart1();
        result.ShouldBe(4268);
    }
    
    [Theory]
    [InlineData("[4096]", "[*2]", 8192)]
    [InlineData("[8192]", "[*2]", 8192)]
    [InlineData("[9999]", "[9]", 9999)]
    [InlineData("[1000]", "[*10]", 1000)]
    [InlineData("[999]", "[9]", 9999)]
    [InlineData("[9999]", "[*1]", 9999)]
    public void ShouldNotExceedFourDigits(string firstInput, string secondInput, int result)
    {
        var display = new Display()
        {
            MaxDisplayDigits = 4
        };

        display.DoOperation(firstInput);
        display.DoOperation(secondInput);

        display.DisplayResult.ShouldBe(result);
    }
    
    [Fact]
    public void DoFullOperationWithMaxFourDigits()
    {
        var solver = new Solver(["[9]", "[*9]", "[/2]", "[1->9]", "[oct]", "[bksp]", "[bksp]"]);
        var result = solver.SolvePart2();
        result.ShouldBe(35332647);
    }
}