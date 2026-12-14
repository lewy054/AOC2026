using Day8;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day8Tests
{
    [Fact]
    public void PasswordInPart1ShouldBeCorrect()
    {
        var parameters = new Parameters()
        {
            Seed = "abcde",
            PasswordStart = 60,
            PasswordLength = 8,
        };
        var password = Solver.GetPassword(parameters);
        password.ShouldBe("dceacbed");
    }
    
    [Fact]
    public void PasswordInPart2ShouldBeCorrect()
    {
        var parameters = new Parameters()
        {
            Seed = "abcde",
            PasswordStart = 60 + 100000000000000,
            PasswordLength = 8,
        };
        var password = Solver.SolvePart2(parameters);
        password.ShouldBe("edebcaac");
    }
}