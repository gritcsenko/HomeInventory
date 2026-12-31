using HomeInventory.Domain.Primitives.Pools;
using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class PooledObjectPolicyExtensionsTests : BaseTest
{
    [Fact]
    public void Create_ShouldReturnRequestedCountOfObjects()
    {
        var expected = Fixture.Create<int>();
        var policy = Substitute.For<IPooledObjectPolicy<object>>();

        var actual = policy.Create(expected);

        actual.Should().HaveCount(expected);
    }
}
