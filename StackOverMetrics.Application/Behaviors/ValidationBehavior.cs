using FluentValidation;
using MediatR;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>: IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var results = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        var validationErrors = results
            .SelectMany(r => r.Errors)
            .Where(e => e != null)
            .Select(e => new ValidationError(e.PropertyName, e.ErrorMessage))
            .ToList();

        if (!validationErrors.Any())
            return await next();

        // ----- Result<T>
        if (typeof(TResponse).IsGenericType &&
            typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var error = new Error(
                Code: "VALIDATION_FAILED",
                Message: "One or more validation errors occurred.",
                Type: ErrorType.Validation,
                Details: validationErrors
            );

            var resultType = typeof(Result<>)
                .MakeGenericType(typeof(TResponse).GenericTypeArguments[0]);

            var failureMethod = resultType.GetMethod(
                nameof(Result<int>.Failure),
                new[] { typeof(Error) }
            )!;

            return (TResponse)failureMethod.Invoke(null, new object[] { error })!;
        }

        // ----- Result (non-generic)
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)ValidationResult.Failure(validationErrors);
        }

        throw new InvalidOperationException(
            $"ValidationBehavior does not support response type {typeof(TResponse).Name}"
        );
    }
}