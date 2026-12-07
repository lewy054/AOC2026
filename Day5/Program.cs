using Day5;
using Infrastructure;

var input = FileHelpers.GetStringValues();

var solver = new Solver(input);
AOCRunner.Run(solver.SolvePart1, "Part 1");

var solver2 = new Solver(input);
AOCRunner.Run(solver2.SolvePart2, "Part 2");
