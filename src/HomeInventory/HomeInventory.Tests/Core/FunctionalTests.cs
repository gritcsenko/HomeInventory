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
}
