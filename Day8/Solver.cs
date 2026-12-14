namespace Day8;

public static partial class Solver
{
    public static string SolvePart1(Parameters parameters)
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

        var password = template.Substring(parameters.PasswordStart - 1, parameters.PasswordLength);
        return password;
    }
}