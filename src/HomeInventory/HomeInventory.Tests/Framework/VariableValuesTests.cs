namespace HomeInventory.Tests.Framework;

[UnitTest]
public sealed class VariableValuesTests
{
    private static readonly Guid _value = Guid.NewGuid();
    private static readonly Guid _other = Guid.NewGuid();
    private readonly VariableValues<Guid> _sut = new();

    [Fact]
    public void TrySet_ShouldReplaceValue_WhenIndexExists()
    {
        _sut.Add(static () => _value);

        var actual = _sut.TrySet(0, static () => _other);

        using var scope = new AssertionScope();
        actual.Should().Be(_other);
        _sut.Values().Should().Equal(_other);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void TrySet_ShouldReturnNoneAndKeepValue_WhenIndexIsOutOfRange(int index)
    {
        _sut.Add(static () => _value);

        var actual = _sut.TrySet(index, static () => _other);

        using var scope = new AssertionScope();
        actual.Should().BeNone();
        _sut.Values().Should().Equal(_value);
    }
}
