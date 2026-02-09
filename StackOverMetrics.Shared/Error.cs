namespace StackOverMetrics.Shared;

public sealed record Error(
    string Code,
    string Message,
    ErrorType Type,
    Exception? Cause = null,
    IEnumerable<object>? Details = null
);