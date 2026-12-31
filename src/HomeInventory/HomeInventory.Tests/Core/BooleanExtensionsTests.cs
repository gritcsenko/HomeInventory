namespace HomeInventory.Tests.Core;

[UnitTest]
public sealed class BooleanExtensionsTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Else_ShouldInvokeAction_OnlyWhenFalse(bool sut, bool expected)
    {
        var invoked = false;

        var actual = sut.Else(() => invoked = true);

        using var scope = new AssertionScope();
        actual.Should().Be(sut);
        invoked.Should().Be(expected);
    }
}
