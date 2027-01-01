using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class JsonElementAssertionsTests() : BaseTest<JsonElementAssertionsTestsGivenContext>(static t => new(t))
{
    private static readonly string _value = Guid.NewGuid().ToString();
    private static readonly string _other = Guid.NewGuid().ToString();

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothNull()
    {
        Given
            .Null<string[]>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, static sut => sut.BeArrayEqualTo(null));

        then
            .Result(static actual => actual.And.Subject.ValueKind.Should().Be(JsonValueKind.Null));
    }

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothEmpty()
    {
        Given
            .New<string[]>(out var valueVar, static () => [])
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, static sut => sut.BeArrayEqualTo([]));

        then
            .Result(static actual => actual.And.Subject.ValueKind.Should().Be(JsonValueKind.Array));
    }

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothHasSameValue()
    {
        Given
            .New<string[]>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, valueVar, static (sut, value) => sut.BeArrayEqualTo(value));

        then
            .Result(static actual => actual.And.Subject.ValueKind.Should().Be(JsonValueKind.Array));
    }

    [Fact]
    public void HaveValue_ShouldReportExpectedAndActual_WhenDifferent()
    {
        Given
            .New(out var valueVar, static () => _value)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.HaveValue(_other));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*to contain \"{_other}\" value, but found \"{_value}\".*"));
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenNullExpectedButArrayFound()
    {
        Given
            .New<string[]>(out var valueVar, static () => [])
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo(null));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenNotArray()
    {
        Given
            .New(out var valueVar, static () => _value)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo([_value]));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenCountDiffers()
    {
        Given
            .New<string[]>(out var valueVar, static () => [_value])
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo([_value, _other]));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenItemDiffers()
    {
        Given
            .New<string[]>(out var valueVar, static () => [_value])
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo([_other]));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArray_ShouldFail_WhenNotArray()
    {
        Given
            .New(out var valueVar, static () => _value)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArray(static _ => { }));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArray_ShouldFail_WhenItemAssertionFails()
    {
        Given
            .New<string[]>(out var valueVar, static () => [_value])
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArray(static e => e.Should().HaveValue(_other)));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeObject_ShouldFail_WhenNotObject()
    {
        Given
            .New<string[]>(out var valueVar, static () => [])
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeObject());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void HaveProperty_ShouldFail_WhenMissing()
    {
        Given
            .New<Dictionary<string, string>>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.HaveProperty(_other));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void HaveValue_ShouldFail_WhenNotString()
    {
        Given
            .New<int>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, valueVar, static (sut, value) => sut.HaveValue(value.ToString(CultureInfo.InvariantCulture)));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArray_ShouldAssertEveryItem()
    {
        Given
            .New<List<string?>>(out var itemsVar, static () => [])
            .New<string[]>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, itemsVar, static (sut, items) => sut.BeArray(e => items.Add(e.GetString())));

        then
            .Result(itemsVar, valueVar, static (_, items, value) => items.Should().Equal(value));
    }

    [Fact]
    public void HaveProperty_ShouldReturnPropertyValue()
    {
        Given
            .New<string>(out var nameVar)
            .New<Dictionary<string, string>, string>(out var valueVar, nameVar, static name => new() { [name] = _value })
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, nameVar, static (sut, name) => sut.HaveProperty(name));

        then
            .Result(static actual => actual.Which.GetString().Should().Be(_value));
    }
}

public sealed class JsonElementAssertionsTestsGivenContext(BaseTest test) : GivenContext<JsonElementAssertionsTestsGivenContext>(test)
{
    public JsonElementAssertionsTestsGivenContext Sut<TValue>(out IVariable<JsonElementAssertions> sut, IVariable<TValue> value, [CallerArgumentExpression(nameof(sut))] string? name = null) =>
        New(out sut, value, static v => JsonSerializer.SerializeToElement(v).Should(), name: name);
}
