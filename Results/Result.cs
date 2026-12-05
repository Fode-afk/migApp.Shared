using System;

namespace migApp.Shared.Results;

public class Result : IResult
{
    public Error Error { get; }
    public bool IsSuccess => Error.Type == ErrorType.None;
    public bool IsFailure => !IsSuccess;

    protected Result(Error error)
    { 
        Error = error;
    }

    public static Result Ok() => new(Error.None);

    public static Result Fail(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (error == Error.None)
            throw new InvalidOperationException("Failure requires a real error.");

        return new(error);
    }

    public static implicit operator Result(Error error) => Fail(error);
}

public class Result<T> : Result, IResult<T>
{
    private readonly T? _value;

    public T Value => IsSuccess
        ? _value
        : throw new InvalidOperationException(
            $"Cannot access Value of a failed result. Error: {Error.Code}");

    private Result(T value) : base(Error.None) => _value = value;

    private Result(Error error) : base(error) { }

    public static Result<T> Ok(T value) => new(value);

    public static new Result<T> Fail(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (error == Error.None)
            throw new InvalidOperationException("Failure requires a real error.");

        return new(error);
    }

    public static implicit operator Result<T>(T value) => Ok(value);
    public static implicit operator Result<T>(Error error) => Fail(error);
}