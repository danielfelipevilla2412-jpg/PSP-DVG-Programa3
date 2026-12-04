using Xunit;
using Programa3.Models;
using Programa3.Infrastructure;

namespace Programa3.Tests;

public sealed class FileReaderTests
{
    private readonly FileReader _reader = new();

    [Fact]
    public void ReadPairs_ValidFile_ReturnsPairs()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "1.5;2.5\n3.5;4.5\n");

            var pairs = _reader.ReadPairs(path);

            Assert.Equal(2, pairs.Count);
            Assert.Equal(new DataPair(1.5, 2.5), pairs.First());
            Assert.Equal(new DataPair(3.5, 4.5), pairs.Last());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ReadPairs_MissingFile_ThrowsException()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.txt");

        Assert.Throws<FileNotFoundException>(
            () => _reader.ReadPairs(path));
    }

    [Theory]
    [InlineData("abc;2")]
    [InlineData("1;abc")]
    [InlineData("1;2;3")]
    [InlineData("NaN;2")]
    [InlineData("1;Infinity")]
    [InlineData("1,5;2")]
    [InlineData("1;")]
    public void ReadPairs_InvalidFormat_ThrowsException(string content)
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, content);

            Assert.Throws<FormatException>(
                () => _reader.ReadPairs(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("1;2")]
    public void ReadPairs_InsufficientData_ThrowsException(string content)
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, content);

            Assert.Throws<InvalidOperationException>(
                () => _reader.ReadPairs(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ReadPairs_IgnoresEmptyLines()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "1;2\n\n3;4\n");

            var pairs = _reader.ReadPairs(path);

            Assert.Equal(2, pairs.Count);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
