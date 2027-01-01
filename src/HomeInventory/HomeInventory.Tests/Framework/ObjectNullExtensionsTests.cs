namespace HomeInventory.Tests.Framework;

[UnitTest]
public class ObjectNullExtensionsTests : BaseTest
{
    [Fact]
    public void ThrowIfNull_ShouldReturnValue_WhenNotNull()
    {
        var expected = new object();

        var actual = expected.ThrowIfNull();

        actual.Should().BeSameAs(expected);
    }

    [Fact]
    public void ThrowIfNull_ShouldThrowWithExpression_WhenNull()
    {
        string? value = null;

        Action action = () => value.ThrowIfNull();

        action.Should().Throw<ArgumentNullException>().WithParameterName(nameof(value));
    }
}
