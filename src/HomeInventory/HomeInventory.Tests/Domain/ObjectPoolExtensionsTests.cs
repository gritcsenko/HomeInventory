using HomeInventory.Domain.Primitives;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class ObjectPoolExtensionsTests : BaseTest
{
    private readonly IObjectPool<object> _pool = Substitute.For<IObjectPool<object>>();

    public ObjectPoolExtensionsTests() => _pool.Get().Returns(_ => Fixture.Create<object>());

    [Fact]
    public void GetScoped_ShouldThrow_WhenPoolIsNull()
    {
        IObjectPool<object> pool = null!;

        var act = pool.GetScoped;

        act.Should().ThrowExactly<ArgumentNullException>();
    }

    [Fact]
    public void GetScoped_ShouldGetObjectFromPool()
    {
        var expected = Fixture.Create<object>();
        _pool.Get().Returns(expected);

        using var actual = _pool.GetScoped();

        actual.Value.Should().BeSameAs(expected);
    }

    [Fact]
    public void GetScoped_ShouldNotReturnObject_BeforeDispose()
    {
        using var handle = _pool.GetScoped();

        _pool.DidNotReceive().Return(Arg.Any<object>());
    }

    [Fact]
    public void Dispose_ShouldReturnObject()
    {
        var expected = Fixture.Create<object>();
        _pool.Get().Returns(expected);
        var sut = _pool.GetScoped();

        sut.Dispose();

        _pool.Received(1).Return(expected);
    }
}
