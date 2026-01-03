namespace Result;

public readonly struct Result<T>
{
    private readonly T _value;
    private readonly string? _error;

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public T Value =>
        IsSuccess
            ? _value
            : throw new InvalidOperationException("Result is a failure.");

    public string Error =>
        IsFailure
            ? _error!
            : throw new InvalidOperationException("Result is a success.");

    private Result(T value)
    {
        _value = value;
        _error = null;
        IsSuccess = true;
    }

    private Result(string error)
    {
        if (string.IsNullOrEmpty(error))
            throw new ArgumentException("Error message must be non-empty.", nameof(error));

        _value = default!;
        _error = error;
        IsSuccess = false;
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value);
    }

    public static Result<T> Failure(string error)
    {
        return new Result<T>(error);
    }

    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<string, TResult> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return IsSuccess ? onSuccess(_value) : onFailure(_error!);
    }

    public Result<TResult> Map<TResult>(Func<T, TResult> map)
    {
        ArgumentNullException.ThrowIfNull(map);

        return IsSuccess
            ? Result<TResult>.Success(map(_value))
            : Result<TResult>.Failure(_error!);
    }

    public Result<TResult> Bind<TResult>(Func<T, Result<TResult>> bind)
    {
        ArgumentNullException.ThrowIfNull(bind);

        return IsSuccess
            ? bind(_value)
            : Result<TResult>.Failure(_error!);
    }

    public bool TryGetValue(out T value)
    {
        if (IsSuccess)
        {
            value = _value;
            return true;
        }

        value = default!;
        return false;
    }

    public static implicit operator Result<T>(T value)
    {
        return Success(value);
    }

    public void Deconstruct(
        out bool isSuccess,
        out T value,
        out string? error)
    {
        isSuccess = IsSuccess;

        if (IsSuccess)
        {
            value = _value;
            error = null;
        }
        else
        {
            value = default!;
            error = _error;
        }
    }
}