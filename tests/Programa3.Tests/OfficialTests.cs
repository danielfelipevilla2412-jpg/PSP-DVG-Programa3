using Xunit;
using Programa3.Infrastructure;
using Programa3.Services;

namespace Programa3.Tests;

public sealed class OfficialTests
{
    private readonly FileReader _reader = new();
    private readonly RegressionService _service = new();

    [Theory]
    [InlineData(1, -22.55, 1.7279, 0.9545, 0.9111, 644.429)]
    [InlineData(2, -4.039, 0.1681, 0.9333, 0.8711, 60.858)]
    [InlineData(3, -23.92, 1.43097, 0.9631, 0.9276, 528.4294)]
    [InlineData(4, -4.604, 0.140164, 0.9480, 0.8988, 49.4994)]
    public void Calculate_OfficialDataset(
        int test,
        double beta0,
        double beta1,
        double r,
        double r2,
        double prediction)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            $"test{test:00}.txt");

        var pairs = _reader.ReadPairs(path);
        var result = _service.Calculate(pairs, 386);

        Assert.Equal(10, result.Count);
        Assert.InRange(result.Beta0, beta0 - 0.01, beta0 + 0.01);
        Assert.InRange(result.Beta1, beta1 - 0.0001, beta1 + 0.0001);
        Assert.InRange(result.R!.Value, r - 0.0001, r + 0.0001);
        Assert.InRange(result.R2!.Value, r2 - 0.0001, r2 + 0.0001);
        Assert.InRange(
            result.Prediction,
            prediction - 0.05,
            prediction + 0.05);
    }
}
