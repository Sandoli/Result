using ResultCore;

namespace ResultTests;

public class ResultTests
{
    [Fact]
    public void Success_HasOkState()
    {
        // Arrange, Act
        var result = Result.Ok(42);

        // Assert
        Assert.True(result.IsOk);
        Assert.False(result.IsError);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Err_HasErrState()
    {
        // Arrange, Act
        var result = Result.Err<int>("error");

        // Assert
        Assert.False(result.IsOk);
        Assert.True(result.IsError);
        Assert.Equal("error", result.Error);
    }

    [Fact]
    public void AccessingValue_OnErr_Throws()
    {
        // Arrange, Act
        var result = Result.Err<int>("boom");

        // Assert
        Assert.Throws<InvalidOperationException>(() => { _ = result.Value; });
    }


    [Fact]
    public void AccessingError_OnOk_Throws()
    {
        // Arrange, Act
        var result = Result.Ok(10);

        // Assert
        Assert.Throws<InvalidOperationException>(() => { _ = result.Error; });
    }

    [Fact]
    public void Match_OnOk_CallsOkFunc()
    {
        // Arrange
        var result = Result.Ok(3);

        // Act
        var text = result.Match(
            v => $"ok:{v}",
            e => $"err:{e}");

        // Assert
        Assert.Equal("ok:3", text);
    }

    [Fact]
    public void Match_OnErr_CallsErrFunc()
    {
        // Arrange
        var result = Result.Err<int>("fail");

        // Act
        var text = result.Match(
            v => $"ok:{v}",
            e => $"err:{e}");

        // Assert
        Assert.Equal("err:fail", text);
    }

    [Fact]
    public void Map_OnOk_TransformsValue()
    {
        // Arrange
        var result = Result.Ok(2);

        // Act
        var mapped = result.Map(x => x * 10);

        // Assert
        Assert.True(mapped.IsOk);
        Assert.Equal(20, mapped.Value);
    }

    [Fact]
    public void Map_OnErr_PropagatesError()
    {
        // Arrange
        var result = Result.Err<int>("nope");

        // Act
        var mapped = result.Map(x => x * 10);

        // Assert
        Assert.True(mapped.IsError);
        Assert.Equal("nope", mapped.Error);
    }

    [Fact]
    public void Bind_OnOk_ChainsResult()
    {
        // Arrange
        var result = Result.Ok(5);

        // Act
        var chained = result.Bind(x =>
            x > 0
                ? Result.Ok("ok")
                : Result.Err<string>("bad"));

        // Assert
        Assert.True(chained.IsOk);
        Assert.Equal("ok", chained.Value);
    }

    [Fact]
    public void Bind_OnErr_PropagatesError()
    {
        // Arrange
        var result = Result.Err<int>("initial");

        // Act
        var chained = result.Bind(_ =>
            Result.Ok("never called"));

        // Assert
        Assert.True(chained.IsError);
        Assert.Equal("initial", chained.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Err_WithInvalidError_Throws(string error)
    {
        // Arrange, Act, Assert
        Assert.Throws<ArgumentException>(() =>
            Result.Err<int>(error!));
    }

    [Fact]
    public void Map_OnErr_DoesNotCallMap()
    {
        // Arrange
        var called = false;
        var result = Result.Err<int>("err");

        // Act
        var mapped = result.Map(x =>
        {
            called = true;
            return x * 2;
        });

        // Assert
        Assert.False(called);
        Assert.True(mapped.IsError);
    }

    [Fact]
    public void Result_CannotBeOkAndErr()
    {
        // Arrange, Act
        var ok = Result.Ok(1);
        var failure = Result.Err<int>("err");

        // Assert
        Assert.True(ok.IsOk);
        Assert.False(ok.IsError);

        Assert.True(failure.IsError);
        Assert.False(failure.IsOk);
    }
}