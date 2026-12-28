namespace HomeInventory.Tests.Framework;

[UnitTest]
public class RandomExtensionsTests : BaseTest
{
    private static readonly int[] _items = [10, 20, 30];
    private readonly Random _random = new FixedRandom(1);

    [Fact]
    public void Peek_ShouldThrow_WhenCollectionIsNull()
    {
        Action action = () => _random.Peek((IReadOnlyCollection<int>)null!);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Peek_ShouldReturnNone_WhenCollectionIsEmpty() => PeekFrom([]).Should().BeNone();

    [Fact]
    public void Peek_ShouldReturnOnlyItem_WhenCollectionHasOne() => PeekFrom(new Queue<int>([10])).Should().Be(10);

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromArray() => PeekFrom(_items).Should().Be(20);

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromList() => PeekFrom(_items.ToList()).Should().Be(20);

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromOtherCollection() => PeekFrom(new Queue<int>(_items)).Should().Be(20);

    [Fact]
    public void Peek_ShouldReturnNone_WhenSpanIsEmpty() => _random.Peek(ReadOnlySpan<int>.Empty).Should().BeNone();

    [Fact]
    public void Peek_ShouldReturnOnlyItem_WhenSpanHasOne()
    {
        ReadOnlySpan<int> span = [10];

        _random.Peek(span).Should().Be(10);
    }

    private Option<int> PeekFrom(IReadOnlyCollection<int> collection) => _random.Peek(collection);

    private sealed class FixedRandom(int value) : Random
    {
        private readonly int _value = value;

        public override int Next(int maxValue) => _value;
    }
}
