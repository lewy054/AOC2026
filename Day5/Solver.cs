namespace Day5;

public class Solver
{
    private readonly HashSet<int> results = [];
    private readonly string[] buttons;

    public Solver(string[] buttons)
    {
        this.buttons = buttons;
    }

    private const int MostButtonPressed = 3;

    public int SolvePart1()
    {
        SolveWithMaxButtonPress(new Display(), 0);
        return results.Sum();
    }

    public int SolvePart2()
    {
        SolveWithLimit(new Display()
        {
            MaxDisplayDigits = 4
        });
        return results.Sum();
    }

    private void SolveWithLimit(Display display)
    {
        if (!results.Add(display.DisplayResult))
        {
            return;
        }

        foreach (var button in buttons)
        {
            var newDisplay = new Display()
            {
                DisplayResult = display.DisplayResult,
                MaxDisplayDigits = display.MaxDisplayDigits
            };

            newDisplay.DoOperation(button);

            SolveWithLimit(newDisplay);
        }
    }

    private void SolveWithMaxButtonPress(Display display, int currentPresses)
    {
        results.Add(display.DisplayResult);
        if (currentPresses == MostButtonPressed)
        {
            return;
        }

        foreach (var button in buttons)
        {
            var newDisplay = new Display()
            {
                DisplayResult = display.DisplayResult
            };
            newDisplay.DoOperation(button);
            SolveWithMaxButtonPress(newDisplay, currentPresses + 1);
        }
    }
}