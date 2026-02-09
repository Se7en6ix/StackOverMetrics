namespace StackOverMetrics.Shared;

public static class ValidationResult
{
    public static Result Failure(IEnumerable<ValidationError> errors)
    {
        return Result.Failure(
            new Error(
                "VALIDATION_FAILED",
                string.Join("; ", errors.Select(e => $"{e.Field}: {e.Message}")),
                ErrorType.Validation
            )
        );
    }
}
