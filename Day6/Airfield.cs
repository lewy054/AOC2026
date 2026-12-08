namespace Day6;

public class Airfield
{
    public Dictionary<int, HashSet<int>> Lights { get; set; } = new();

    public void RemoveOuterLights()
    {
        var outerLights = Lights.Where(e => e.Value.Count() < 4).ToList();
        foreach (var outerLight in outerLights)
        {
            if (!Lights.Remove(outerLight.Key, out var neighbors))
            {
                continue;
            }
            foreach (var neighbor in neighbors)
            {
                if (Lights.TryGetValue(neighbor, out var neighborSet))
                {
                    neighborSet.Remove(outerLight.Key);
                }
            }
        }
    }
    
    public void CreateAirfieldLights(string[] input)
    {
        foreach (var line in input)
        {
            var fromTo = line.Split('-');
            var from = int.Parse(fromTo[0]);

            if (!Lights.TryGetValue(from, out var value))
            {
                value = [];
                Lights[from] = value;
            }

            foreach (var toString in fromTo[1].Split(','))
            {
                var to = int.Parse(toString);

                if (!Lights.ContainsKey(to))
                    Lights[to] = new HashSet<int>();
                value.Add(to);
                Lights[to].Add(from);
            }
        }
    }
}