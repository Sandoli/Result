using BenchmarkDotNet.Running;

namespace ResultBenchmarks;

public static class Program
{
    public static void Main()
    {
        BenchmarkRunner.Run<JsonParsingBenchmarks>();
    }
}