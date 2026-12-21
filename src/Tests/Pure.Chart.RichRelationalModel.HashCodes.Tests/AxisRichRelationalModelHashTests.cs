using System.Collections;
using Pure.Chart.RichRelationalModel.Abstractions;
using Pure.HashCodes;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Guid = Pure.Primitives.Guid.Guid;

namespace Pure.Chart.RichRelationalModel.HashCodes.Tests;

public sealed record AxisRichRelationalModelHashTests
{
    private readonly byte[] _typePrefix =
    [
        116,
        93,
        157,
        1,
        112,
        81,
        34,
        125,
        166,
        203,
        161,
        255,
        81,
        169,
        177,
        171,
    ];

    [Fact]
    public void ProduceCorrectHashFromModel()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(model);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromValues()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(id, legend);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHash()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(
            new DeterminedHash(id),
            legend
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHash()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(id, legend);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHash()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(
            id,
            new DeterminedHash(
                (model as RelationalModel.Abstractions.IAxisRelationalModel).Legend
            )
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHash()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(
            new DeterminedHash(id),
            legend
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHash()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(
                (model as RelationalModel.Abstractions.IAxisRelationalModel).Legend
            )
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHash()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(
            id,
            new DeterminedHash(
                (model as RelationalModel.Abstractions.IAxisRelationalModel).Legend
            )
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromHashes()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        IAxisRichRelationalModel model = new AxisRichRelationalModel(id, legend);

        AxisRichRelationalModelHash expected = new AxisRichRelationalModelHash(model);
        AxisRichRelationalModelHash actual = new AxisRichRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(
                (model as RelationalModel.Abstractions.IAxisRelationalModel).Legend
            )
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        AxisRichRelationalModelHash hash = new AxisRichRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(legend)
        );

        IEnumerable hashEnumerable = hash;
        IEnumerator<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(id))
                .Concat(new DeterminedHash(legend))
        ).GetEnumerator();

        bool equal = true;

        foreach (object item in hashEnumerable)
        {
            _ = expectedHash.MoveNext();
            if ((byte)item != expectedHash.Current)
            {
                equal = false;
                break;
            }
        }

        Assert.True(equal);
    }

    [Fact]
    public void ProducesCorrectHash()
    {
        IGuid id = new Guid();
        IString legend = new RandomString();

        AxisRichRelationalModelHash hash = new AxisRichRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(legend)
        );

        IEnumerable<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(id))
                .Concat(new DeterminedHash(legend))
        );

        Assert.Equal(expectedHash, hash);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AxisRichRelationalModelHash(
                new Guid(),
                new RandomString()
            ).Equals(
                new AxisRichRelationalModelHash(
                    new Guid(),
                    new RandomString()
                )
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AxisRichRelationalModelHash(
                new Guid(),
                new RandomString()
            ).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AxisRichRelationalModelHash(
                new Guid(),
                new RandomString()
            ).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AxisRichRelationalModelHash(
                new Guid(),
                new RandomString()
            ).ToString()
        );
    }
}
