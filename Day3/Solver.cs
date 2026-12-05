using Infrastructure;

namespace Day3;

public static class Solver
{
    private const char TreeSign = '#';

    public static int SolvePart1(string[] map)
    {
        var treeIndexes = GetTreeIndexes(map);
        var squareCount = 0;
        foreach (var (y, xLine) in treeIndexes.Take(treeIndexes.Count - 1))
        {
            for (int y1 = y + 1; y1 < map.Length; y1++)
            {
                var xNextLine = treeIndexes[y1];
                var sameElements = xLine.Intersect(xNextLine).ToList();
                for (var i = 0; i < sameElements.Count; i++)
                {
                    for (var j = i + 1; j < sameElements.Count; j++)
                    {
                        if (IsSquare(sameElements[i], sameElements[j], y, y1))
                        {
                            squareCount++;
                        }
                    }
                }
            }
        }

        return squareCount;
    }

    public static int SolvePart2(string[] map)
    {
        return 0;
    }

    public static Dictionary<int, IList<int>> GetTreeIndexes(string[] map)
    {
        var treeIndexes = new Dictionary<int, IList<int>>();
        for (var y = 0; y < map.Length; y++)
        {
            var treeIndexesHorizontal = map[y].AllIndexesOf(TreeSign.ToString()).ToList();
            treeIndexes.Add(y, treeIndexesHorizontal);
        }

        return treeIndexes;
    }
    
    private static bool IsSquare(int x1, int x2, int y1, int y2)
    {
        var width = x2 - x1;
        var height = y2 - y1;

        return width == height;
    }
}