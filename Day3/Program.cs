using Day3;
using Infrastructure;

var map = FileHelpers.GetLines();

AOCRunner.Run(() => Solver.SolvePart1(map), "Part 1");
AOCRunner.Run(() => Solver.SolvePart2(map), "Part 2");