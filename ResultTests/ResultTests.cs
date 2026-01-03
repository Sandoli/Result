using Result;

namespace ResultTests;

public class ResultTests
{
    [Fact]
    public void Success_HasSuccessState()
    {
        // Arrange, Act
        var result = Result<int>.Success(42);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Failure_HasFailureState()
    {
        // Arrange, Act
        var result = Result<int>.Failure("error");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal("error", result.Error);
    }

    [Fact]
    public void AccessingValue_OnFailure_Throws()
    {
        // Arrange, Act
        var result = Result<int>.Failure("boom");

        // Assert
        Assert.Throws<InvalidOperationException>(() => { _ = result.Value; });
    }


    [Fact]
    public void AccessingError_OnSuccess_Throws()
    {
        // Arrange, Act
        var result = Result<int>.Success(10);

        // Assert
        Assert.Throws<InvalidOperationException>(() => { _ = result.Error; });
    }

    [Fact]
    public void Match_OnSuccess_CallsSuccessFunc()
    {
        // Arrange
        var result = Result<int>.Success(3);

        // Act
        var text = result.Match(
            v => $"ok:{v}",
            e => $"err:{e}");

        // Assert
        Assert.Equal("ok:3", text);
    }

    [Fact]
    public void Match_OnFailure_CallsFailureFunc()
    {
        // Arrange
        var result = Result<int>.Failure("fail");

        // Act
        var text = result.Match(
            v => $"ok:{v}",
            e => $"err:{e}");

        // Assert
        Assert.Equal("err:fail", text);
    }

    [Fact]
    public void Map_OnSuccess_TransformsValue()
    {
        // Arrange
        var result = Result<int>.Success(2);

        // Act
        var mapped = result.Map(x => x * 10);

        // Assert
        Assert.True(mapped.IsSuccess);
        Assert.Equal(20, mapped.Value);
    }

    [Fact]
    public void Map_OnFailure_PropagatesError()
    {
        // Arrange
        var result = Result<int>.Failure("nope");

        // Act
        var mapped = result.Map(x => x * 10);

        // Assert
        Assert.True(mapped.IsFailure);
        Assert.Equal("nope", mapped.Error);
    }

    [Fact]
    public void Bind_OnSuccess_ChainsResult()
    {
        // Arrange
        var result = Result<int>.Success(5);

        // Act
        var chained = result.Bind(x =>
            x > 0
                ? Result<string>.Success("ok")
                : Result<string>.Failure("bad"));

        // Assert
        Assert.True(chained.IsSuccess);
        Assert.Equal("ok", chained.Value);
    }

    [Fact]
    public void Bind_OnFailure_PropagatesError()
    {
        // Arrange
        var result = Result<int>.Failure("initial");

        // Act
        var chained = result.Bind(_ =>
            Result<string>.Success("never called"));

        // Assert
        Assert.True(chained.IsFailure);
        Assert.Equal("initial", chained.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Failure_WithInvalidError_Throws(string error)
    {
        // Arrange, Act, Assert
        Assert.Throws<ArgumentException>(() =>
            Result<int>.Failure(error!));
    }

    [Fact]
    public void Map_OnFailure_DoesNotCallMap()
    {
        // Arrange
        var called = false;
        var result = Result<int>.Failure("err");

        // Act
        var mapped = result.Map(x =>
        {
            called = true;
            return x * 2;
        });

        // Assert
        Assert.False(called);
        Assert.True(mapped.IsFailure);
    }

    [Fact]
    public void Result_CannotBeSuccessAndFailure()
    {
        // Arrange, Act
        var success = Result<int>.Success(1);
        var failure = Result<int>.Failure("err");

        // Assert
        Assert.True(success.IsSuccess);
        Assert.False(success.IsFailure);

        Assert.True(failure.IsFailure);
        Assert.False(failure.IsSuccess);
    }

    [Fact]
    public void Deconstruct_OnSuccess_ReturnsSuccessStateValueAndNullError()
    {
        var result = Result<int>.Success(42);

        var (isSuccess, value, error) = result;

        Assert.True(isSuccess);
        Assert.Equal(42, value);
        Assert.Null(error);
    }

    [Fact]
    public void Deconstruct_OnFailure_ReturnsFailureStateDefaultValueAndError()
    {
        var result = Result<int>.Failure("boom");

        var (isSuccess, value, error) = result;

        Assert.False(isSuccess);
        Assert.Equal(0, value);
        Assert.Equal("boom", error);
    }

    [Fact]
    public void Deconstruct_OnFailure_SetsReferenceValueToNull()
    {
        var result = Result<string>.Failure("error");

        var (_, value, _) = result;

        Assert.Null(value);
    }

    [Fact]
    public void Deconstruct_NeverReturnsValueAndErrorTogether()
    {
        var success = Result<int>.Success(1);
        var failure = Result<int>.Failure("err");

        var (_, successValue, successError) = success;
        var (_, failureValue, failureError) = failure;

        Assert.NotNull(successValue);
        Assert.Null(successError);

        Assert.Equal(0, failureValue);
        Assert.NotNull(failureError);
    }
}