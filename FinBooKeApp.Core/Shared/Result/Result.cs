namespace FinBooKeApp.Core.Shared.Result;

public record Result<T>
{
    public T? Value { get; }

    public Result(T value) => Value = value;

    public Result() => Value = default;

    public bool HasValue()
    {
        return Value != null;
    }
}

public record Result<T, E>
    where E : Enum
{
    public T? Value { get; }
    public E ErrorCode { get; }

    public Result(T value)
    {
        Value = value;
        ErrorCode = default!;
    }

    public Result(E errorCode)
    {
        Value = default;
        ErrorCode = errorCode;
    }

    public bool HasValue()
    {
        return Value != null && EqualityComparer<E>.Default.Equals(ErrorCode, default);
    }
};

public static class Result
{
    public static Result<T> Ok<T>(T value) => new(value);

    public static Result<T> Error<T>() => new();

    public static Result<T, E> Ok<T, E>(T value)
        where E : Enum => new(value);

    public static Result<T, E> Error<T, E>(E error)
        where E : Enum => new(error);
}
