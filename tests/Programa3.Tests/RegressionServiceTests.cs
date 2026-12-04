using Xunit;
using Programa3.Models;
using Programa3.Services;
using PairList = Programa3.DataStructures.LinkedList<Programa3.Models.DataPair>;

namespace Programa3.Tests;

public sealed class RegressionServiceTests
{
    private readonly RegressionService _service = new();

    private static PairList CreatePairs(
        params (double X, double Y)[] values)
    {
        var pairs = new PairList();

        foreach (var value in values)
            pairs.Add(new DataPair(value.X, value.Y));

        return pairs;
    }

    [Fact]
    public void Calculate_PerfectPositiveCorrelation()
    {
        var pairs = CreatePairs((1, 3), (2, 5), (3, 7));

        var result = _service.Calculate(pairs, 4);

        Assert.Equal(1, result.Beta0, 9);
        Assert.Equal(2, result.Beta1, 9);
        Assert.Equal(1, result.R!.Value, 9);
        Assert.Equal(1, result.R2!.Value, 9);
        Assert.Equal(9, result.Prediction, 9);
    }

    [Fact]
    public void Calculate_PerfectNegativeCorrelation()
    {
        var pairs = CreatePairs((1, 7), (2, 5), (3, 3));

        var result = _service.Calculate(pairs, 4);

        Assert.Equal(9, result.Beta0, 9);
        Assert.Equal(-2, result.Beta1, 9);
        Assert.Equal(-1, result.R!.Value, 9);
        Assert.Equal(1, result.R2!.Value, 9);
        Assert.Equal(1, result.Prediction, 9);
    }

    [Fact]
    public void Calculate_ZeroCorrelation()
    {
        var pairs = CreatePairs((1, 1), (2, 2), (3, 1));

        var result = _service.Calculate(pairs, 4);

        Assert.Equal(0, result.Beta1, 9);
        Assert.Equal(0, result.R!.Value, 9);
        Assert.Equal(0, result.R2!.Value, 9);
    }

    [Fact]
    public void Calculate_EmptyList_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => _service.Calculate(new PairList(), 4));
    }

    [Fact]
    public void Calculate_OnePair_ThrowsException()
    {
        var pairs = CreatePairs((1, 2));

        Assert.Throws<ArgumentException>(
            () => _service.Calculate(pairs, 4));
    }

    [Fact]
    public void Calculate_ConstantX_ThrowsException()
    {
        var pairs = CreatePairs((2, 1), (2, 3), (2, 5));

        Assert.Throws<InvalidOperationException>(
            () => _service.Calculate(pairs, 4));
    }

    [Fact]
    public void Calculate_ConstantY_UndefinedCorrelation()
    {
        var pairs = CreatePairs((1, 5), (2, 5), (3, 5));

        var result = _service.Calculate(pairs, 4);

        Assert.Equal(5, result.Beta0, 9);
        Assert.Equal(0, result.Beta1, 9);
        Assert.Null(result.R);
        Assert.Null(result.R2);
        Assert.Equal(5, result.Prediction, 9);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Calculate_InvalidData_ThrowsException(double value)
    {
        var pairs = CreatePairs((1, 2), (2, value));

        Assert.Throws<ArgumentException>(
            () => _service.Calculate(pairs, 4));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Calculate_InvalidXk_ThrowsException(double value)
    {
        var pairs = CreatePairs((1, 2), (2, 4));

        Assert.Throws<ArgumentException>(
            () => _service.Calculate(pairs, value));
    }
}
