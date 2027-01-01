namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class ObjectExtensionsTests() : BaseTest<ObjectExtensionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void GetComparer_ShouldReturnForValueType()
    {
        Given
            .New<Ulid>(out var valueVar);

        var then = When
            .Invoked(static () => ObjectExtensions.GetComparer<Ulid>());

        then
            .Result(valueVar, static (actual, value) =>
            {
                actual.Should().NotBeNull();
                actual(value, value).Should().BeTrue();
            });
    }

    [Fact]
    public void GetComparer_ShouldReturnForReferenceType()
    {
        Given
            .New<string>(out var valueVar);

        var then = When
            .Invoked(static () => ObjectExtensions.GetComparer<string>());

        then
            .Result(valueVar, static (actual, value) =>
            {
                actual.Should().NotBeNull();
                actual(value, value).Should().BeTrue();
            });
    }

    [Fact]
    public void GetComparer_ShouldReturnForObject()
    {
        Given
            .New<int>(out var valueVar);

        var then = When
            .Invoked(static () => ObjectExtensions.GetComparer<object>());

        then
            .Result(valueVar, static (actual, value) =>
            {
                actual.Should().NotBeNull();
                actual(value, (long)value).Should().BeTrue();
            });
    }

    [Fact]
    public void GetComparer_ShouldReturnForNumeric()
    {
        Given
            .New<int>(out var valueVar);

        var then = When
            .Invoked(static () => ObjectExtensions.GetComparer<int>());

        then
            .Result(valueVar, static (actual, value) =>
            {
                actual.Should().NotBeNull();
                actual(value, value).Should().BeTrue();
            });
    }
}

public sealed class ObjectExtensionsTestsGivenContext : GivenContext<ObjectExtensionsTestsGivenContext>
{
    public ObjectExtensionsTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeUlid();
}
