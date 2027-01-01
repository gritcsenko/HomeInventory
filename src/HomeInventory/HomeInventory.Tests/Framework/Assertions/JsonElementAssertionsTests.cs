using System.Text.Json;
using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class JsonElementAssertionsTests() : BaseTest<JsonElementAssertionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothNull()
    {
        Given
            .New(out var jsonVar, static () => """{"key":null}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Invoked(sutVar, static sut => sut.BeArrayEqualTo(null));

        then
            .Result(static actual => actual.And.Subject.ValueKind.Should().Be(JsonValueKind.Null));
    }

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothEmpty()
    {
        Given
            .New(out var jsonVar, static () => """{"key":[]}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Invoked(sutVar, static sut => sut.BeArrayEqualTo([]));

        then
            .Result(static actual => actual.And.Subject.ValueKind.Should().Be(JsonValueKind.Array));
    }

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothHasSameValue()
    {
        Given
            .New<string[]>(out var expectedVar)
            .New(out var jsonVar, expectedVar, static expected => JsonSerializer.Serialize(new { key = expected }))
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Invoked(sutVar, expectedVar, static (sut, expected) => sut.BeArrayEqualTo(expected));

        then
            .Result(static actual => actual.And.Subject.ValueKind.Should().Be(JsonValueKind.Array));
    }

    [Fact]
    public void HaveValue_ShouldReportExpectedAndActual_WhenDifferent()
    {
        Given
            .New(out var jsonVar, static () => """{"key":"actual"}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.HaveValue("expected"));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match("*to contain \"expected\" value, but found \"actual\".*"));
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenNullExpectedButArrayFound()
    {
        Given
            .New(out var jsonVar, static () => """{"key":[]}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo(null));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenNotArray()
    {
        Given
            .New(out var jsonVar, static () => """{"key":"value"}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo(["value"]));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenCountDiffers()
    {
        Given
            .New(out var jsonVar, static () => """{"key":["value"]}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo(["value", "other"]));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenItemDiffers()
    {
        Given
            .New(out var jsonVar, static () => """{"key":["value"]}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArrayEqualTo(["other"]));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArray_ShouldFail_WhenNotArray()
    {
        Given
            .New(out var jsonVar, static () => """{"key":"value"}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArray(static _ => { }));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArray_ShouldFail_WhenItemAssertionFails()
    {
        Given
            .New(out var jsonVar, static () => """{"key":["value"]}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeArray(static e => e.Should().HaveValue("other")));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeObject_ShouldFail_WhenNotObject()
    {
        Given
            .New(out var jsonVar, static () => """{"key":[]}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeObject());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void HaveProperty_ShouldFail_WhenMissing()
    {
        Given
            .New(out var jsonVar, static () => """{"key":{}}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.HaveProperty("missing"));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void HaveValue_ShouldFail_WhenNotString()
    {
        Given
            .New(out var jsonVar, static () => """{"key":1}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Caught(sutVar, static sut => sut.HaveValue("1"));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void BeArray_ShouldAssertEveryItem()
    {
        Given
            .New<List<string?>>(out var itemsVar, static () => [])
            .New(out var jsonVar, static () => """{"key":["first","second"]}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Invoked(sutVar, itemsVar, static (sut, items) => sut.BeArray(e => items.Add(e.GetString())));

        then
            .Result(itemsVar, static (_, items) => items.Should().Equal("first", "second"));
    }

    [Fact]
    public void HaveProperty_ShouldReturnPropertyValue()
    {
        Given
            .New(out var jsonVar, static () => """{"key":{"inner":"value"}}""")
            .Sut(out var sutVar, jsonVar);

        var then = When
            .Invoked(sutVar, static sut => sut.HaveProperty("inner"));

        then
            .Result(static actual => actual.Which.GetString().Should().Be("value"));
    }
}

public sealed class JsonElementAssertionsTestsGivenContext(BaseTest test) : GivenContext<JsonElementAssertionsTestsGivenContext, JsonElementAssertions, string>(test)
{
    protected override JsonElementAssertions CreateSut(string arg) => JsonElement.Parse(arg).GetProperty("key").Should();
}
