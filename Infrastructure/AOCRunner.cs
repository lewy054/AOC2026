using System.Diagnostics;

namespace Infrastructure;

public static class AOCRunner
{
    public static void Run<T>(Func<T> action, string part)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = action();
        stopwatch.Stop();

        Console.WriteLine($"{part}: {result} ({stopwatch.Elapsed.TotalMilliseconds:F3} ms)");
    }
}