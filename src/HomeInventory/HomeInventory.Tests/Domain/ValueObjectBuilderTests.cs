using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public sealed class ValueObjectBuilderTests
{
    private static readonly Guid _value = Guid.NewGuid();
    private readonly TestBuilder _sut = new();

    [Fact]
    public void Build_ShouldReturnObject_WhenValueIsSpecified()
    {
        _sut.WithValue(_value);

        var actual = _sut.Build();

        actual.Should().BeSuccess().Which.Value.Should().Be(_value);
    }

    [Fact]
    public void Build_ShouldFail_WhenNoValue()
    {
        var actual = _sut.Build();

        actual.Should().BeFailure().Which.Should().BeOfType<ValueNotSpecifiedError>();
    }

    [Fact]
    public void Build_ShouldFail_WhenCalledAgainWithoutValue()
    {
        _sut.WithValue(_value);
        _ = _sut.Build();

        var actual = _sut.Build();

        actual.Should().BeFailure().Which.Should().BeOfType<ValueNotSpecifiedError>();
    }

    private sealed record TestObject(Guid Value) : IValueObject<TestObject>;

    private sealed class TestBuilder : ValueObjectBuilder<TestBuilder, TestObject, Guid>
    {
        protected override TestObject ToObject(Guid value) => new(value);
    }
}
