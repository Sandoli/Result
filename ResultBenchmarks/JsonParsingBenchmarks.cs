using BenchmarkDotNet.Attributes;
using System.Text.Json;
using ResultBenchmarks;
using ResultCore;

[MemoryDiagnoser]
public class JsonParsingBenchmarks
{
    public static Person ParseWithException(string json)
    {
        return JsonSerializer.Deserialize<Person>(json)!;
    }

    public static Result<Person> ParseWithResult(string json)
    {
        try
        {
            var person = JsonSerializer.Deserialize<Person>(json);
            return person is not null
                ? Result.Ok(person)
                : Result.Err<Person>("Deserialization returned null");
        }
        catch (JsonException ex)
        {
            return Result.Err<Person>(ex.Message);
        }
    }

    
    private const string Json = """
                                {
                                    "Name": "Alice",
                                    "Age": "not a number"
                                }
                                """;

    [Benchmark]
    public void Parse_With_Exception()
    {
        try
        {
            _ = ParseWithException(Json);
        }
        catch (JsonException)
        {
            // swallow
        }
    }
    
    [Benchmark]
    public Result<Person> Parse_With_Result()
    {
        return ParseWithResult(Json);
    }
}