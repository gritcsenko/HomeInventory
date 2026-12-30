namespace HomeInventory.Tests.Core;

[UnitTest]
public class StringExtensionsTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("userId", "userId")]
    [InlineData("UserId", "userId")]
    public void ToCamelCase_Should_LowerOnlyFirstCharacter(string value, string expected)
    {
        var actual = value.ToCamelCase();

        actual.Should().Be(expected);
    }
}
