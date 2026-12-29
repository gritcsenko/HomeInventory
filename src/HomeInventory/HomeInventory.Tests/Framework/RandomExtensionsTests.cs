namespace HomeInventory.Tests.Framework;

[UnitTest]
public class RandomExtensionsTests : BaseTest
{
    private static readonly int[] _items = [10, 20, 30];
    private readonly Random _random = new FixedRandom(1);

    [Fact]
    public void Peek_ShouldThrow_WhenCollectionIsNull()
    {
        IReadOnlyCollection<int> collection = null!;

        Action action = () => PeekFrom(collection);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Peek_ShouldReturnNone_WhenCollectionIsEmpty()
    {
        var collection = Array.Empty<int>();

        var actual = PeekFrom(collection);

        actual.Should().BeNone();
    }

    [Fact]
    public void Peek_ShouldReturnOnlyItem_WhenCollectionHasOne()
    {
        var collection = new Queue<int>([10]);

        var actual = PeekFrom(collection);

        actual.Should().Be(10);
    }

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromArray()
    {
        var collection = _items;

        var actual = PeekFrom(collection);

        actual.Should().Be(20);
    }

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromList()
    {
        var collection = _items.ToList();

        var actual = PeekFrom(collection);

        actual.Should().Be(20);
    }

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromOtherCollection()
    {
        var collection = new Queue<int>(_items);

        var actual = PeekFrom(collection);

        actual.Should().Be(20);
    }

    [Fact]
    public void Peek_ShouldReturnNone_WhenSpanIsEmpty()
    {
        var span = ReadOnlySpan<int>.Empty;

        var actual = _random.Peek(span);

        actual.Should().BeNone();
    }

    [Fact]
    public void Peek_ShouldReturnOnlyItem_WhenSpanHasOne()
    {
        ReadOnlySpan<int> span = [10];

        var actual = _random.Peek(span);

        actual.Should().Be(10);
    }

    private Option<int> PeekFrom(IReadOnlyCollection<int> collection) => _random.Peek(collection);

    private sealed class FixedRandom(int value) : Random
    {
        private readonly int _value = value;

        public override int Next(int maxValue) => _value;
    }
}
