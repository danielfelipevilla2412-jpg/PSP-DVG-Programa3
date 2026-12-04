using Xunit;
using Programa3.Models;
using Programa3.Services;
using PairList = Programa3.DataStructures.LinkedList<Programa3.Models.DataPair>;

namespace Programa3.Tests;

public sealed class RegressionEdgeCaseTests
{
    private readonly RegressionService _service = new();

    [Fact]
    public void Calculate_ConstantDecimalX_ThrowsException()
    {
        var pairs = new PairList();

        pairs.Add(new DataPair(0.1, 1));
        pairs.Add(new DataPair(0.1, 2));
        pairs.Add(new DataPair(0.1, 3));

        Assert.Throws<InvalidOperationException>(
            () => _service.Calculate(pairs, 4));
    }

    [Fact]
    public void Calculate_ConstantDecimalY_UndefinedCorrelation()
    {
        var pairs = new PairList();

        pairs.Add(new DataPair(1, 0.1));
        pairs.Add(new DataPair(2, 0.1));
        pairs.Add(new DataPair(3, 0.1));

        var result = _service.Calculate(pairs, 4);

        Assert.Equal(0.1, result.Beta0, 9);
        Assert.Equal(0, result.Beta1, 9);
        Assert.Null(result.R);
        Assert.Null(result.R2);
        Assert.Equal(0.1, result.Prediction, 9);
    }

    [Fact]
    public void Calculate_NullPair_ThrowsException()
    {
        var pairs = new PairList();

        pairs.Add(new DataPair(1, 2));
        pairs.Add(null!);

        Assert.Throws<ArgumentException>(
            () => _service.Calculate(pairs, 4));
    }

    [Fact]
    public void Calculate_ExtremelySmallVariation_ThrowsException()
    {
        var pairs = new PairList();

        pairs.Add(new DataPair(1e-200, 1));
        pairs.Add(new DataPair(2e-200, 2));

        Assert.Throws<ArithmeticException>(
            () => _service.Calculate(pairs, 4));
    }

    [Fact]
    public void Calculate_Overflow_ThrowsException()
    {
        var pairs = new PairList();

        pairs.Add(new DataPair(double.MaxValue, 1));
        pairs.Add(new DataPair(-double.MaxValue, 2));

        Assert.Throws<OverflowException>(
            () => _service.Calculate(pairs, 4));
    }
}
