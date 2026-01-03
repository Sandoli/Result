namespace ResultCore;

public static class Result
{
    public static Result<T> Ok<T>(T value) => Result<T>.Ok(value);

    public static Result<T> Err<T>(string error) => Result<T>.Err(error);
}

public readonly struct Result<T>
{
    private readonly T _value;
    private readonly string? _error;

    public bool IsOk { get; }
    public bool IsError => !IsOk;

    public T Value =>
        IsOk ? _value : throw new InvalidOperationException("Result is a failure.");

    public string Error =>
        IsError ? _error! : throw new InvalidOperationException("Result is a success.");

    private Result(T value)
    {
        _value = value;
        _error = null;
        IsOk = true;
    }

    private Result(string error)
    {
        if (string.IsNullOrEmpty(error))
            throw new ArgumentException("Error message must be non-empty.", nameof(error));

        _value = default!;
        _error = error;
        IsOk = false;
    }

    internal static Result<T> Ok(T value)
    {
        return new Result<T>(value);
    }

    internal static Result<T> Err(string error)
    {
        return new Result<T>(error);
    }

    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<string, TResult> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return IsOk ? onSuccess(_value) : onFailure(_error!);
    }

    public Result<TResult> Map<TResult>(Func<T, TResult> map)
    {
        ArgumentNullException.ThrowIfNull(map);

        return IsOk
            ? Result<TResult>.Ok(map(_value))
            : Result<TResult>.Err(_error!);
    }

    public Result<TResult> Bind<TResult>(Func<T, Result<TResult>> bind)
    {
        ArgumentNullException.ThrowIfNull(bind);

        return IsOk
            ? bind(_value)
            : Result<TResult>.Err(_error!);
    }

    public bool TryGetValue(out T value)
    {
        if (IsOk)
        {
            value = _value;
            return true;
        }

        value = default!;
        return false;
    }

    public static implicit operator Result<T>(T value)
    {
        return Ok(value);
    }
}