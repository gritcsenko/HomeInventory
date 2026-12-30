namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class ObjectExtensionsTests : BaseTest
{
    [Fact]
    public void GetComparer_ShouldReturnForValueType()
    {
        AutoFaker.CustomizeUlid();
        var value = AutoFaker.Generate<Ulid>();
        var actual = ObjectExtensions.GetComparer<Ulid>();

        using var scope = new AssertionScope();
        actual.Should().NotBeNull();
        actual(value, value).Should().BeTrue();
    }

    [Fact]
    public void GetComparer_ShouldReturnForReferenceType()
    {
        var value = AutoFaker.Generate<string>();
        var actual = ObjectExtensions.GetComparer<string>();

        using var scope = new AssertionScope();
        actual.Should().NotBeNull();
        actual(value, value).Should().BeTrue();
    }

    [Fact]
    public void GetComparer_ShouldReturnForObject()
    {
        var value = AutoFaker.Generate<int>();
        var actual = ObjectExtensions.GetComparer<object>();

        using var scope = new AssertionScope();
        actual.Should().NotBeNull();
        actual(value, (long)value).Should().BeTrue();
    }

    [Fact]
    public void GetComparer_ShouldReturnForNumeric()
    {
        var value = AutoFaker.Generate<int>();
        var actual = ObjectExtensions.GetComparer<int>();

        using var scope = new AssertionScope();
        actual.Should().NotBeNull();
        actual(value, value).Should().BeTrue();
    }
}
