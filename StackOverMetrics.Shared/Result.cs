namespace StackOverMetrics.Shared;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }

    protected Result(bool isSuccess, Error? error)
    {
        if (isSuccess && error != null)
            throw new InvalidOperationException("Success result cannot have an error.");

        if (!isSuccess && error == null)
            throw new InvalidOperationException("Failure result must have an error.");

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);


    public static Result Failure(Error error) => new(false, error);

    public TResult Match<TResult>(
        Func<TResult> onSuccess,
        Func<Error, TResult> onFailure)
    {
        return IsSuccess
            ? onSuccess()
            : onFailure(Error!);
    }
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool isSuccess, T? value, Error? error)
        : base(isSuccess, error)
    {
        Value = value;
    }

    public static Result<T> Success(T value)
        => new(true, value, null);

    public static new Result<T> Failure(Error error)
        => new(false, default, error);

    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<Error, TResult> onFailure)
    {
        return IsSuccess
            ? onSuccess(Value!)
            : onFailure(Error!);
    }

    public Result<TOut> Map<TOut>(Func<T, TOut> mapper)
    {
        if (IsFailure)
            return Result<TOut>.Failure(Error!);

        return Result<TOut>.Success(mapper(Value!));
    }

    public Result<TOut> Bind<TOut>(Func<T, Result<TOut>> func)
    {
        if (IsFailure)
            return Result<TOut>.Failure(Error!);

        return func(Value!);
    }

    public async Task<Result<TOut>> BindAsync<TOut>(
        Func<T, Task<Result<TOut>>> func)
    {
        if (IsFailure)
            return Result<TOut>.Failure(Error!);

        return await func(Value!);
    }
}


