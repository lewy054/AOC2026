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
}