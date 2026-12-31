using HomeInventory.Domain.Primitives;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class PoolObjectActivatorExtensionsTests : BaseTest
{
    [Fact]
    public void Pull_ShouldThrow_WhenActivatorIsNull()
    {
        IPoolObjectActivator<object> activator = null!;

        var act = () => activator.Pull(Fixture.Create<int>());

        act.Should().ThrowExactly<ArgumentNullException>();
    }

    [Fact]
    public void Pull_ShouldReturnRequestedCountOfObjects()
    {
        var expected = Fixture.Create<int>();
        var activator = Substitute.For<IPoolObjectActivator<object>>();

        var actual = activator.Pull(expected);

        actual.Should().HaveCount(expected);
    }
}
