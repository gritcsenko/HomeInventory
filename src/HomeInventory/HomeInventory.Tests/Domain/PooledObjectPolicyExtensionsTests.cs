using HomeInventory.Domain.Primitives;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class PooledObjectPolicyExtensionsTests : BaseTest
{
    [Fact]
    public void Create_ShouldThrow_WhenPolicyIsNull()
    {
        IPooledObjectPolicy<object> policy = null!;

        var act = () => policy.Create(Fixture.Create<int>());

        act.Should().ThrowExactly<ArgumentNullException>();
    }

    [Fact]
    public void Create_ShouldReturnRequestedCountOfObjects()
    {
        var expected = Fixture.Create<int>();
        var policy = Substitute.For<IPooledObjectPolicy<object>>();

        var actual = policy.Create(expected);

        actual.Should().HaveCount(expected);
    }
}
