using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.Behaviors;

public static class ValidationResult
{
    public static Result Failure(IEnumerable<ValidationError> errors)
    {
        return Result.Failure(
            new Error(
                "VALIDATION_FAILED",
                "One or more validation errors occurred.",
                ErrorType.Validation,
                Details: errors
            )
        );
    }
}

