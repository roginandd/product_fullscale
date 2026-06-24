namespace ProductApi.Common;

public enum ResultError
{
    None,
    NotFound,
    Validation,
    Conflict
}

public class Result
{
    public bool IsSuccess { get; }

    public string? Error { get; }

    public ResultError ErrorType { get; }

    protected Result(bool isSuccess, string? error, ResultError errorType)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() => new(true, null, ResultError.None);

    public static Result NotFound(string error) => new(false, error, ResultError.NotFound);

    public static Result Invalid(string error) => new(false, error, ResultError.Validation);

    public static Result Conflict(string error) => new(false, error, ResultError.Conflict);
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool isSuccess, T? value, string? error, ResultError errorType)
        : base(isSuccess, error, errorType)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(true, value, null, ResultError.None);

    public static new Result<T> NotFound(string error) => new(false, default, error, ResultError.NotFound);

    public static new Result<T> Invalid(string error) => new(false, default, error, ResultError.Validation);

    public static new Result<T> Conflict(string error) => new(false, default, error, ResultError.Conflict);
}
