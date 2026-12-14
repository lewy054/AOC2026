
using Day8;
using Infrastructure;

var input = FileHelpers.GetLines();

var seed = input[0][6..];
var passwordStart = int.Parse(Regexes.IntRegex().Match(input[1]).Value);
var passwordLength = int.Parse(Regexes.IntRegex().Match(input[2]).Value);
var parameters = new Parameters()
{
    Seed = seed,
    PasswordLength = passwordLength,
    PasswordStart = passwordStart
};

AOCRunner.Run(() => Solver.SolvePart1(parameters), "Part 1");
