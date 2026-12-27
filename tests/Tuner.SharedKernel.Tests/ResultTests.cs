namespace Tuner.SharedKernel.Tests;

public class ResultTests
{
    private static readonly Error NotFound = new(ErrorKind.NotFound, "config.block_not_found", "Block not found.");

    [Fact]
    public void SuccessHasNoError()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Null(result.Error);
    }

    [Fact]
    public void FailureCarriesTheError()
    {
        var result = Result.Failure(NotFound);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Same(NotFound, result.Error);
    }

    [Fact]
    public void ValueConvertsToSuccess()
    {
        Result<int> result = 42;

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Null(result.Error);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void ErrorConvertsToFailure()
    {
        Result<int> result = NotFound;

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Same(NotFound, result.Error);
    }

    [Fact]
    public void ErrorConvertsToFailureWithoutValue()
    {
        Result result = NotFound;

        Assert.True(result.IsFailure);
        Assert.Same(NotFound, result.Error);
    }

    [Fact]
    public void SuccessAcceptsAnInterfaceType()
    {
        // C# has no implicit conversion from an interface, so lists need this method.
        IReadOnlyList<int> list = [1, 2];

        Result<IReadOnlyList<int>> result = Result.Success(list);

        Assert.True(result.IsSuccess);
        Assert.Same(list, result.Value);
    }

    [Fact]
    public void GenericFailureCarriesTheError()
    {
        var result = Result.Failure<int>(NotFound);

        Assert.True(result.IsFailure);
        Assert.Same(NotFound, result.Error);
    }

    [Fact]
    public void ReadingValueOfFailureThrows()
    {
        // One value type and one reference type: neither may quietly return its default.
        Result<int> number = NotFound;
        Result<string> text = NotFound;

        Assert.Throws<InvalidOperationException>(() => number.Value);
        Assert.Throws<InvalidOperationException>(() => text.Value);
    }
}
