namespace AxionMarket.Application.Common;

public class Result
{
    public bool Succeeded { get; }
    public string Message { get; }

    protected Result(bool succeeded, string message)
    {
        Succeeded = succeeded;
        Message = message;
    }

    public static Result Success(string message = "") => new(true, message);
    public static Result Failure(string message) => new(false, message);
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool succeeded, string message, T? value) : base(succeeded, message)
    {
        Value = value;
    }

    public static Result<T> Success(T value, string message = "") => new(true, message, value);
    public static new Result<T> Failure(string message) => new(false, message, default);
}
