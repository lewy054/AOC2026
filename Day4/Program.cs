using Day4;
using Infrastructure;

var input = FileHelpers.GetLines();

AOCRunner.Run(() => Solver.SolvePart1(input), "Part 1");
AOCRunner.Run(() => Solver.SolvePart2(string.Join("", input)), "Part 2");