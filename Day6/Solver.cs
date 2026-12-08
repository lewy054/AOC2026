namespace Day6;

public class Solver
{
    public static int SolvePart1(string[] input)
    {
        var airfield = new Airfield();
        airfield.CreateAirfieldLights(input);

        while (airfield.Lights.Count > 1)
        {
            airfield.RemoveOuterLights();
        }

        return airfield.Lights.First().Key;
    }

}