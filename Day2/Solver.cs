namespace Day2;

public class Solver
{
    private string pattern = "roygbv";

    public int SolvePart1(string plan)
    {
        int totalDistance = 0;
        var patternIndex = 0;
        var previousePatternIndex = 0;
        foreach (var waypoint in plan)
        {
            do
            {
                patternIndex++;

                if (patternIndex == pattern.Length)
                {
                    patternIndex = 0;
                }

                totalDistance++;

            } while (pattern[patternIndex] != waypoint);
            
        }

        return totalDistance;
    }

    // public int SolvePart2(string program, string plan)
    // {
    // }
}