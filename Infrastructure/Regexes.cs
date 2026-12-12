using System.Text.RegularExpressions;

namespace Infrastructure;

public static partial class Regexes
{
    [GeneratedRegex("\\d+")]
    public static partial Regex NumbersRegex();
    
    [GeneratedRegex(@"[+*]")]
    public static partial Regex PlusAndMultiplySymbols();
    
    [GeneratedRegex(@"\{([^}]*)\}")]
    public static partial Regex NumbersBetweenCurlyBrace();
    
    [GeneratedRegex(@"\[(.*?)\]")]
    public static partial Regex CharsBetweenSquareBracket();
    
    [GeneratedRegex(@"-?\d+")]
    public static partial Regex IntRegex();

    [GeneratedRegex(@"-?\d+")]
    public static partial Regex LongRegex();
    
    [GeneratedRegex(@"\r?\n\s*\r?\n")]
    public static partial Regex SectionRegex();
    
    [GeneratedRegex(@"^(?<name>[A-Z]+)\s+is\s+at\s+(?<x>[+-]?\d+)\s*,\s*(?<y>[+-]?\d+)$")]
    public static partial Regex At();

    [GeneratedRegex(@"^(?<name>[A-Z]+)\s+is\s+(?<x>[+-]?\d+)\s*,\s*(?<y>[+-]?\d+)\s+from\s+(?<ref>[A-Z]+)$")]
    public static partial Regex From();

    [GeneratedRegex(@"^(?<name>[A-Z]+)\s+is\s+between\s+(?<ref1>[A-Z]+)\s+and\s+(?<ref2>[A-Z]+)$")]
    public static partial Regex Between();
}