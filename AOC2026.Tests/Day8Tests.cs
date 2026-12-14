using Day8;
using Shouldly;
using Xunit;

namespace AOC2026.Tests;

public class Day8Tests
{
    [Fact]
    public void PasswordShouldBeCorrect()
    {
        var parameters = new Parameters()
        {
            Seed = "abcde",
            PasswordStart = 60,
            PasswordLength = 8,
        };
        var password = Solver.SolvePart1(parameters);
        password.ShouldBe("dceacbed");

    }
}