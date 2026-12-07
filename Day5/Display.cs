using System.Text.RegularExpressions;
using Infrastructure;

namespace Day5;

public class Display
{
    private int displayResult;
    public int DisplayResult
    {
        get => displayResult;
        set
        {
            if (MaxDisplayDigits.HasValue && value.ToString().Length > MaxDisplayDigits.Value)
            {
                return;
            }

            displayResult = value;
        }
    }

    public int? MaxDisplayDigits { get; set; }

    public void DoOperation(string button)
    {
        switch (button)
        {
            case var b when Regex.IsMatch(b, @"^\[(\d+)\]$"):
            {
                // [A]
                var match = Regex.Match(b, @"^\[(\d+)\]$");
                var a = int.Parse(match.Groups[1].Value);
                if (DisplayResult == 0)
                {
                    DisplayResult = a;
                    break;
                }

                var result = DisplayResult + a.ToString();
                DisplayResult = int.Parse(result);
                break;
            }

            case var b when Regex.IsMatch(b, @"^\[\*(\d+)\]$"):
            {
                // [*A]
                var match = Regex.Match(b, @"^\[\*(\d+)\]$");
                var a = int.Parse(match.Groups[1].Value);
                DisplayResult *= a;
                break;
            }

            case var b when Regex.IsMatch(b, @"^\[/(\d+)\]$"):
            {
                // [/A]
                var match = Regex.Match(b, @"^\[/(\d+)\]$");
                var a = int.Parse(match.Groups[1].Value);
                DisplayResult /= a;
                break;
            }

            case var b when Regex.IsMatch(b, @"^\[(\d+)->(\d+)\]$"):
            {
                // [A->B]
                var match = Regex.Match(b, @"^\[(\d+)->(\d+)\]$");
                var a = int.Parse(match.Groups[1].Value);
                var replacement = int.Parse(match.Groups[2].Value);
                var resultString = DisplayResult.ToString().Replace(a.ToString(), replacement.ToString());
                DisplayResult = int.Parse(resultString);
                break;
            }

            case "[oct]":
                string octal = Convert.ToString(DisplayResult, 8);
                DisplayResult = int.Parse(octal);
                break;

            case "[bksp]":
                var displayString = DisplayResult.ToString();
                if (displayString.Length == 1)
                {
                    DisplayResult = 0;
                    break;
                }

                DisplayResult = int.Parse(displayString[0..^1]);
                break;
        }
    }
}