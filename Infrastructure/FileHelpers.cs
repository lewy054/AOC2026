
using System.Text.RegularExpressions;

namespace Infrastructure;

public static partial class FileHelpers
{
    private static string ResolvePath(string fileName)
        => Path.Combine(AppContext.BaseDirectory, fileName);

    /// <summary>
    /// Reads the entire file as text.
    /// Example: GetFileContent() => "123\n456"
    /// </summary>
    public static string GetFileContent(string fileName = "input.txt")
        => File.ReadAllText(ResolvePath(fileName));

    /// <summary>
    /// Reads the file line by line.
    /// Example: GetLines() => ["123", "456"]
    /// </summary>
    public static string[] GetLines(string fileName = "input.txt")
        => File.ReadAllLines(ResolvePath(fileName));
    
    public static string GetLine(string fileName = "input.txt")
        => File.ReadAllLines(ResolvePath(fileName))[0];

    /// <summary>
    /// Reads each line as an integer.
    /// Example: GetIntLines() => [123, 456]
    /// </summary>
    public static int[] GetIntLines(string fileName = "input.txt")
        => GetLines(fileName).Select(int.Parse).ToArray();

    /// <summary>
    /// Reads each line as a long.
    /// Example: GetLongLines() => [123L, 456L]
    /// </summary>
    public static long[] GetLongLines(string fileName = "input.txt")
        => GetLines(fileName).Select(long.Parse).ToArray();

    /// <summary>
    /// Extracts all integers from the file.
    /// Example: GetInts() => [123, -45]
    /// </summary>
    public static int[] GetInts(string fileName = "input.txt")
        => ExtractInts(GetFileContent(fileName));

    /// <summary>
    /// Extracts all long values from the file.
    /// Example: GetLongs() => [123L, 9999999999L]
    /// </summary>
    public static long[] GetLongs(string fileName = "input.txt")
        => ExtractLongs(GetFileContent(fileName));

    /// <summary>
    /// Extracts all integers from text.
    /// Example: ExtractInts("A12 B-34") => [12, -34]
    /// </summary>
    public static int[] ExtractInts(string text)
        => Regexes.IntRegex().Matches(text)
            .Select(m => int.Parse(m.Value))
            .ToArray();

    /// <summary>
    /// Extracts all long values from text.
    /// Example: ExtractLongs("A12 B9999999999") => [12L, 9999999999L]
    /// </summary>
    public static long[] ExtractLongs(string text)
        => Regexes.LongRegex().Matches(text)
            .Select(m => long.Parse(m.Value))
            .ToArray();

    /// <summary>
    /// Splits the file into sections separated by blank lines.
    /// Example: GetSections() => ["A\nB", "C\nD"]
    /// </summary>
    public static string[] GetSections(string fileName = "input.txt")
        => SplitSections(GetFileContent(fileName));

    /// <summary>
    /// Splits text into sections separated by blank lines.
    /// Example: SplitSections("A\nB\n\nC") => ["A\nB", "C"]
    /// </summary>
    public static string[] SplitSections(string text)
        => Regexes.SectionRegex().Split(text.Trim())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToArray();

    /// <summary>
    /// Reads sections and extracts integers from each one.
    /// Example: GetIntSections() => [[1, 2], [3, 4]]
    /// </summary>
    public static int[][] GetIntSections(string fileName = "input.txt")
        => GetSections(fileName)
            .Select(ExtractInts)
            .ToArray();

    /// <summary>
    /// Reads the file as a character grid.
    /// Example: GetCharGrid() => [['.', '#'], ['#', '.']]
    /// </summary>
    public static char[][] GetCharGrid(string fileName = "input.txt")
        => GetLines(fileName)
            .Select(line => line.ToCharArray())
            .ToArray();
    
    /// <summary>
    /// Reads a single line and splits it by whitespace.
    /// Example: GetStringValues() => ["123", "abc", "456"]
    /// </summary>
    public static string[] GetStringValues(string fileName = "input.txt")
        => GetLine(fileName)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
}
