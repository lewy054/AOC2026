using System.Text;
using Infrastructure;

namespace Day8;

public static partial class Solver
{
    public static string SolvePart1(string[] input)
    {
        var seed = input[0][6..];
        var passwordStart = int.Parse(Regexes.IntRegex().Match(input[1]).Value);
        var passwordLength = int.Parse(Regexes.IntRegex().Match(input[2]).Value);
        var parameters = new Parameters()
        {
            Seed = seed,
            PasswordLength = passwordLength,
            PasswordStart = passwordStart
        };

        return GetPassword(parameters);
    }

    public static string SolvePart2(string[] input)
    {
        var seed = input[0][6..];
        var passwordStart = int.Parse(Regexes.IntRegex().Match(input[1]).Value);
        var passwordLength = int.Parse(Regexes.IntRegex().Match(input[2]).Value);
        var parameters = new Parameters()
        {
            Seed = seed,
            PasswordLength = passwordLength,
            PasswordStart = passwordStart + 100000000000000
        };
        return SolvePart2(parameters);
    }

    public static string SolvePart2(Parameters parameters)
    {
        var sb = new StringBuilder();
        var currentPasswordIndex = parameters.PasswordStart - 1;
        while (sb.Length < parameters.PasswordLength)
        {
            var character = FindPasswordChar(parameters, currentPasswordIndex);
            sb.Append(character);
            currentPasswordIndex++;
        }

        return sb.ToString();
    }

    private static char FindPasswordChar(Parameters parameters, long lastPasswordIndex)
    {
        long currentIndex = lastPasswordIndex;

        while (currentIndex >= parameters.Seed.Length)
        {
            var step = FindStep(currentIndex, parameters.Seed.Length);

            var startIndex = step - 1;
            var previousLength = GetSequenceLength(parameters.Seed.Length, step - 1);
            var relativePosition = currentIndex - previousLength;

            currentIndex = startIndex + step - 1 - relativePosition;
        }

        var character = parameters.Seed[(int)currentIndex];
        return character;
    }

    private static long FindStep(long targetIndex, int seedLength)
    {
        long minSteps = 1;
        long maxSteps = (long)Math.Sqrt(2 * (targetIndex - seedLength)) + 2;

        while (minSteps < maxSteps)
        {
            var mid = minSteps + (maxSteps - minSteps) / 2;
            var currentLength = GetSequenceLength(seedLength, mid);

            if (currentLength > targetIndex)
            {
                maxSteps = mid;
            }
            else
            {
                minSteps = mid + 1;
            }
        }

        return minSteps;
    }

    public static long GetSequenceLength(long length, long n)
    {
        return length + n * (n + 1) / 2;
    }

    public static string GetPassword(Parameters parameters)
    {
        var template = parameters.Seed;
        var iterator = 1;
        while (template.Length <= parameters.PasswordStart + parameters.PasswordLength)
        {
            var newSegment = new string(template
                .Substring(iterator - 1, iterator)
                .Reverse()
                .ToArray());
            template += newSegment;
            iterator++;
        }

        var password = template.Substring((int)(parameters.PasswordStart - 1), parameters.PasswordLength);
        return password;
    }
}