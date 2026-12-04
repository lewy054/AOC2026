namespace Day2;

public class Solver
{
    private const string Pattern = "roygbv";

    public int SolvePart1(string program)
    {
        int totalDistance = 0;
        var patternIndex = 0;
        foreach (var waypoint in program)
        {
            do
            {
                patternIndex++;

                if (patternIndex == Pattern.Length)
                {
                    patternIndex = 0;
                }

                totalDistance++;
            } while (Pattern[patternIndex] != waypoint);
        }

        return totalDistance;
    }

    public int SolvePart2(string program)
    {
        var rearrangedProgram = "";
        var initialWaypoint = 'r';
        var waypointIndex = GetBestWaypointIndex(program, initialWaypoint);

        while (true)
        {
            var startWaypoint = program[waypointIndex];
            var waypointCount = program.Count(e => e == startWaypoint);
            rearrangedProgram += new string(startWaypoint, waypointCount);
            program = program.Replace(startWaypoint.ToString(), "");
            if (program.Length == 0)
            {
                break;
            }

            waypointIndex = GetBestWaypointIndex(program, startWaypoint);
        }

        var result = SolvePart1(rearrangedProgram);
        return result;
    }

    private int GetNextWaypointIndex(string program, int waypointIndex)
    {
        var waypoint = Pattern[waypointIndex];
        var biggestDistanceWaypointIndex = program.IndexOf(waypoint);
        return biggestDistanceWaypointIndex;
    }

    private int GetBestWaypointIndex(string program, char currentWaypoint)
    {
        var index = Pattern.IndexOf(currentWaypoint);

        foreach (var _ in Pattern)
        {
            var result = GetNextWaypointIndex(program, index);

            if (result != -1)
            {
                return result;
            }

            index--;

            if (index < 0)
            {
                index = Pattern.Length - 1;
            }
        }

        return -1;
    }
}