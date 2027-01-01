using HomeInventory.Domain.Primitives.Pools;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class DefaultPooledObjectPolicyTests : BaseTest
{
    [Fact]
    public void Create_ShouldPassArgumentsToConstructor()
    {
        var expected = Fixture.Create<Guid>();
        var sut = new DefaultPooledObjectPolicy<TestObject>(expected);

        var actual = sut.Create();

        actual.Value.Should().Be(expected);
    }

    [Fact]
    public void Return_ShouldAcceptObject_WhenNotResettable()
    {
        var actual = DefaultPooledObjectPolicy<object>.Instance.Return(Fixture.Create<object>());

        actual.Should().BeTrue();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Return_ShouldReturnResultOfTryReset_WhenResettable(bool expected)
    {
        var resettable = Substitute.For<Microsoft.Extensions.ObjectPool.IResettable>();
        resettable.TryReset().Returns(expected);

        var actual = DefaultPooledObjectPolicy<Microsoft.Extensions.ObjectPool.IResettable>.Instance.Return(resettable);

        actual.Should().Be(expected);
    }

    private sealed record TestObject(Guid Value);
}
