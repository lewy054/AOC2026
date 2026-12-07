using Day5;
using Infrastructure;

var input = FileHelpers.GetStringValues();

var solver = new Solver(input);
AOCRunner.Run(solver.SolvePart1, "Part 1");
// AOCRunner.Run(() => Solver.SolvePart2(string.Join("", input)), "Part 2");