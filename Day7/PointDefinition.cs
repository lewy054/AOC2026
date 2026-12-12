namespace Day7;

public record PointDefinition(
    string Name,
    Operation Operation,
    int? X = null,
    int? Y = null,
    string? Reference = null,
    string? SecondReference = null
);