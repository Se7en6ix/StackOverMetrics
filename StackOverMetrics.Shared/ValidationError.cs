namespace StackOverMetrics.Shared;

public sealed record ValidationError(
    string Field,
    string Message
);

