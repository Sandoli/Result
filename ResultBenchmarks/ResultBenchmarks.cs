using BenchmarkDotNet.Attributes;
using ResultCore;

namespace ResultBenchmarks;

[MemoryDiagnoser]
public class ResultBenchmarks
{
    private Result<int> _failure;
    private Result<int> _success;
    
    [GlobalSetup]
    public void Setup()
    {
        _success = Result.Ok(42);
        _failure = Result.Err<int>("error");
    }

    // -------------------------
    // Création
    // -------------------------

    [Benchmark]
    public Result<int> Create_Success()
    {
        return Result.Ok(42);
    }

    [Benchmark]
    public Result<int> Create_Failure()
    {
        return Result.Err<int>("error");
    }

    // -------------------------
    // Accès
    // -------------------------

    [Benchmark]
    public int Read_Value()
    {
        return _success.Value;
    }

    [Benchmark]
    public string Read_Error()
    {
        return _failure.Error;
    }

    // -------------------------
    // Map
    // -------------------------

    [Benchmark]
    public Result<int> Map_Success()
    {
        return _success.Map(x => x + 1);
    }

    [Benchmark]
    public Result<int> Map_Failure()
    {
        return _failure.Map(x => x + 1);
    }

    // -------------------------
    // Bind
    // -------------------------

    [Benchmark]
    public Result<int> Bind_Success()
    {
        return _success.Bind(x => Result.Ok(x + 1));
    }

    [Benchmark]
    public Result<int> Bind_Failure()
    {
        return _failure.Bind(x => Result.Ok(x + 1));
    }

    // Comparisons
    [Benchmark]
    public int Nullable_Value()
    {
        int? value = 42;
        return value.Value;
    }

    [Benchmark]
    public int TryCatch()
    {
        try
        {
            return 42;
        }
        catch
        {
            return -1;
        }
    }
}