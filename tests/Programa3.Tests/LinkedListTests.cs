using Xunit;
using Programa3.Models;
using PairList = Programa3.DataStructures.LinkedList<Programa3.Models.DataPair>;

namespace Programa3.Tests;

public sealed class LinkedListTests
{
    [Fact]
    public void NewList_IsEmpty()
    {
        var pairs = new PairList();

        Assert.Equal(0, pairs.Count);
        Assert.Empty(pairs);
    }

    [Fact]
    public void Add_IncreasesCount()
    {
        var pairs = new PairList();

        pairs.Add(new DataPair(1, 2));
        pairs.Add(new DataPair(3, 4));

        Assert.Equal(2, pairs.Count);
    }

    [Fact]
    public void Enumeration_PreservesInsertionOrder()
    {
        var pairs = new PairList();

        pairs.Add(new DataPair(1, 2));
        pairs.Add(new DataPair(3, 4));
        pairs.Add(new DataPair(5, 6));

        Assert.Equal(
            new[]
            {
                new DataPair(1, 2),
                new DataPair(3, 4),
                new DataPair(5, 6)
            },
            pairs.ToArray());
    }
}
