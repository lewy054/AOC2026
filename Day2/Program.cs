using Day2;
using Infrastructure;

var testInput = FileHelpers.GetLine();
var solver = new Solver();
AOCRunner.Run(() => solver.SolvePart1(testInput), "Part 1");
AOCRunner.Run(() => solver.SolvePart2(testInput), "Part 2");