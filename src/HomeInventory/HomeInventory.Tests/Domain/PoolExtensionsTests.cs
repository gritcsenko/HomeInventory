using HomeInventory.Domain.Primitives;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class PoolExtensionsTests : BaseTest
{
    private readonly IPool<object> _pool = Substitute.For<IPool<object>>();

    public PoolExtensionsTests() => _pool.Pull().Returns(_ => Fixture.Create<object>());

    [Fact]
    public void PullScoped_ShouldThrow_WhenPoolIsNull()
    {
        IPool<object> pool = null!;

        var act = pool.PullScoped;

        act.Should().ThrowExactly<ArgumentNullException>();
    }

    [Fact]
    public void PullScoped_ShouldReturnPulledObject()
    {
        var expected = Fixture.Create<object>();
        _pool.Pull().Returns(expected);

        using var actual = _pool.PullScoped();

        actual.PooledObject.Should().BeSameAs(expected);
    }

    [Fact]
    public void PullScoped_ShouldNotPushObject_BeforeDispose()
    {
        using var handle = _pool.PullScoped();

        _pool.DidNotReceive().Push(Arg.Any<object>());
    }

    [Fact]
    public void Dispose_ShouldPushObjectBack()
    {
        var expected = Fixture.Create<object>();
        _pool.Pull().Returns(expected);
        var sut = _pool.PullScoped();

        sut.Dispose();

        _pool.Received(1).Push(expected);
    }
}
