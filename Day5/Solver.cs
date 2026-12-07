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
        Solve(new Display(), 0);
        return results.Sum();
    }

    private void Solve(Display display, int currentPresses)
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
            Solve(newDisplay, currentPresses + 1);
        }
    }
    
    // public int SolvePart2(string[] buttons)
    // {
    // }
}