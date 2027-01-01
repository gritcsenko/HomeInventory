namespace HomeInventory.Tests.Core;

[UnitTest]
public sealed class FunctionalTests
{
    [Fact]
    public void Identity_ShouldReturnSameInstance_WhenReference()
    {
        var expected = new object();

        var actual = Functional.Identity(expected);

        actual.Should().BeSameAs(expected);
    }

    [Fact]
    public void Identity_ShouldReturnSameValue_WhenValueType()
    {
        var expected = Guid.NewGuid();

        var actual = Functional.Identity(expected);

        actual.Should().Be(expected);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ToFunc_ShouldInvokeActionAndReturnValue(bool expected)
    {
        var argument = new object();
        object? captured = null;
        var sut = Functional.ToFunc<object>(x => captured = x, expected);

        var actual = sut(argument);

        using var scope = new AssertionScope();
        actual.Should().Be(expected);
        captured.Should().BeSameAs(argument);
    }
}
