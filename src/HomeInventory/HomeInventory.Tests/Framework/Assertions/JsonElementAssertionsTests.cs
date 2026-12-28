using System.Text.Json;
using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class JsonElementAssertionsTests : BaseTest
{
    private const string _rootProperty = "key";

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothNull()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":null}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArrayEqualTo(null);

        action.Should().NotThrow();
    }

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothEmpty()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":[]}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArrayEqualTo([]);

        action.Should().NotThrow();
    }

    [Fact]
    public void BeArrayEqualTo_ShouldPass_WhenBothHasSameValue()
    {
        var expected = new[] { "value" };
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":["{{expected[0]}}"]}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArrayEqualTo(expected);

        action.Should().NotThrow();
    }

    [Fact]
    public void HaveValue_ShouldReportExpectedAndActual_WhenDifferent()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":"actual"}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.HaveValue("expected");

        action.Should().Throw<XunitException>()
            .Which.Message.Should().Match("*to contain \"expected\" value, but found \"actual\".*");
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenNullExpectedButArrayFound()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":[]}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArrayEqualTo(null);

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenNotArray()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":"value"}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArrayEqualTo(["value"]);

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenCountDiffers()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":["value"]}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArrayEqualTo(["value", "other"]);

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void BeArrayEqualTo_ShouldFail_WhenItemDiffers()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":["value"]}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArrayEqualTo(["other"]);

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void BeArray_ShouldFail_WhenNotArray()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":"value"}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArray(static _ => { });

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void BeArray_ShouldFail_WhenItemAssertionFails()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":["value"]}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeArray(static e => e.Should().HaveValue("other"));

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void BeObject_ShouldFail_WhenNotObject()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":[]}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.BeObject();

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void HaveProperty_ShouldFail_WhenMissing()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":{} }""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.HaveProperty("missing");

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void HaveValue_ShouldFail_WhenNotString()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":1}""");
        var sut = CreateSut(document, _rootProperty);

        Action action = () => sut.HaveValue("1");

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void BeArray_ShouldAssertEveryItem()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":["first","second"]}""");
        var sut = CreateSut(document, _rootProperty);
        var actual = new List<string?>();

        sut.BeArray(e => actual.Add(e.GetString()));

        actual.Should().Equal("first", "second");
    }

    [Fact]
    public void HaveProperty_ShouldReturnPropertyValue()
    {
        using var document = JsonDocument.Parse($$"""{"{{_rootProperty}}":"value"}""");
        var sut = document.RootElement.Should();

        var actual = sut.HaveProperty(_rootProperty);

        actual.Which.GetString().Should().Be("value");
    }

    private static JsonElementAssertions CreateSut(JsonDocument document, string rootProperty) => document.RootElement.GetProperty(rootProperty).Should();
}
