namespace StackOverMetrics.Shared;

public static class Errors
{
    public static Error Business(string code, string message)
        => new(code, message, ErrorType.Business);

    public static Error Validation(string code, string message)
        => new(code, message, ErrorType.Validation);

    public static Error NotFound(string code, string message)
        => new(code, message, ErrorType.NotFound);

    public static Error Unauthorized(string code, string message)
        => new(code, message, ErrorType.Unauthorized);

    public static Error Infrastructure(string code, string message, Exception ex)
        => new(code, message, ErrorType.Infrastructure, ex);

    public static Error Unexpected(Exception ex)
        => new("UNEXPECTED", "An unexpected error occurred.", ErrorType.Unexpected, ex);
}
