using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.ValueObjects;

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

        Action action = () => _random.Peek(collection);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Peek_ShouldReturnNone_WhenCollectionIsEmpty()
    {
        IReadOnlyCollection<int> collection = Array.Empty<int>();

        var actual = _random.Peek(collection);

        actual.Should().BeNone();
    }

    [Fact]
    public void Peek_ShouldReturnOnlyItem_WhenCollectionHasOne()
    {
        var collection = new Queue<int>([10]);

        var actual = _random.Peek(collection);

        actual.Should().Be(10);
    }

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromArray()
    {
        IReadOnlyCollection<int> collection = _items;

        var actual = _random.Peek(collection);

        actual.Should().Be(20);
    }

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromList()
    {
        var collection = _items.ToList();

        var actual = _random.Peek(collection);

        actual.Should().Be(20);
    }

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromSpannableCollection()
    {
        var collection = EnumerationItemsCollection.CreateFor<MeasurementType>();

        var actual = _random.Peek(collection);

        actual.Should().Be(collection.ElementAt(1));
    }

    [Fact]
    public void Peek_ShouldReturnSelectedItem_FromOtherCollection()
    {
        var collection = new Queue<int>(_items);

        var actual = _random.Peek(collection);

        actual.Should().Be(20);
    }

    [Fact]
    public void Peek_ShouldReturnNone_WhenCollectionEndsBeforeSelectedItem()
    {
        var random = new FixedRandom(_items.Length);
        var collection = new Queue<int>(_items);

        var actual = random.Peek(collection);

        actual.Should().BeNone();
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

    private sealed class FixedRandom(int value) : Random
    {
        private readonly int _value = value;

        public override int Next(int maxValue) => _value;
    }
}
