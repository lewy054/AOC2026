using Infrastructure;

namespace Day4;

public static class Solver
{
    private const char IllegibleColorSign = '?';

    public static int SolvePart1(string[] barCodes)
    {
        var total = 0;
        foreach (var barCode in barCodes)
        {
            var result =  GetShortestInstructionsCount(barCode);
            total += result;
        }

        return total;
    }

    public static int GetShortestInstructionsCount(string barCode)
    {
        List<(int length, string barCode)> shortestPatterns = [];
        for (var i = 1; i < barCode.Length + 1; i++)
        {
            var chunks = barCode.Chunk(i).ToList();
            var allChunksEqual = chunks.All(e => e.AsSpan().SequenceEqual([.. chunks[0].Take(e.Length)]));
            if (allChunksEqual)
            {
                return Math.Min(i, shortestPatterns.Select(e => e.length).DefaultIfEmpty(i).Min());
            }

            for (var j = 0; j < chunks[0].Length; j++)
            {
                var chunkJPlace = chunks.Select(e => j < e.Length ? e[j] : IllegibleColorSign).ToArray();
                var colors = chunkJPlace.Where(e => e != IllegibleColorSign).Distinct().ToList();
                if (colors.Count > 1)
                {
                    break;
                }

                var colorToReplace = colors.Count == 0 ? 'v' : colors[0];
                
                foreach (var chunk in chunks)
                {
                    if (chunk.Length > j && chunk[j] == IllegibleColorSign)
                    {

                        chunk[j] = colorToReplace;
                    }
                }
            }

            var pattern = string.Concat(chunks.Select(chars => new string(chars)));
            if (pattern.Contains(IllegibleColorSign))
            {
                continue;
            }
            shortestPatterns.Add((FindMinimumInstructions(barCode, pattern), pattern));
        }

        return shortestPatterns.MinBy(e=> e.length).length;
    }

    public static int SolvePart2(string barCode)
    {
        return GetShortestInstructionsCount(barCode);
    }


    private static int FindMinimumInstructions(string originalBarcode, string completedBarcode)
    {
        for (var i = 1; i <= completedBarcode.Length; i++)
        {
            var pattern = completedBarcode.Substring(0, i);

            var matches = Enumerable.Range(0, originalBarcode.Length)
                .All(j => originalBarcode[j] == '?' || originalBarcode[j] == pattern[j % i]);

            if (matches)
            {
                return i;
            }
        }

        return completedBarcode.Length;
    }
}