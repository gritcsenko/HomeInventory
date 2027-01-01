using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class DefaultObjectPoolDiscardTests : BaseTest
{
    private readonly IPooledObjectPolicy<IDisposable> _policy = Substitute.For<IPooledObjectPolicy<IDisposable>>();
    private readonly List<IDisposable> _created = [];

    public DefaultObjectPoolDiscardTests()
    {
        _policy.Create().Returns(_ => CreateObject());
        _policy.Return(Arg.Any<IDisposable>()).Returns(true);
    }

    [Fact]
    public void Return_ShouldNotDisposeObject_WhenItIsStored()
    {
        var stored = Substitute.For<IDisposable>();
        var sut = CreateSut();

        sut.Return(stored);

        stored.DidNotReceive().Dispose();
    }

    [Fact]
    public void Return_ShouldDisposeObject_WhenPoolIsFull()
    {
        var rejected = Substitute.For<IDisposable>();
        var sut = CreateSut();
        sut.Fill(sut.Capacity);

        sut.Return(rejected);

        rejected.Received(1).Dispose();
    }

    [Fact]
    public void Return_ShouldDisposeObject_WhenPolicyRejectsIt()
    {
        _policy.Return(Arg.Any<IDisposable>()).Returns(false);
        var rejected = Substitute.For<IDisposable>();
        var sut = CreateSut();

        sut.Return(rejected);

        rejected.Received(1).Dispose();
    }

    [Fact]
    public void Clear_ShouldDisposeEveryObjectOnce()
    {
        var sut = CreateSut();
        sut.Fill(sut.Capacity);

        sut.Clear();

        _created.Should().AllSatisfy(static x => x.Received(1).Dispose());
    }

    [Fact]
    public void Clear_ShouldNotReturnObjectsToPolicy()
    {
        var sut = CreateSut();
        sut.Fill(sut.Capacity);

        sut.Clear();

        _policy.DidNotReceive().Return(Arg.Any<IDisposable>());
    }

    [Fact]
    public void Capacity_ShouldDisposeRemovedObjectsOnce_WhenLowered()
    {
        var removedCount = Fixture.Create<int>();
        var capacity = Fixture.Create<int>();
        var sut = CreateSut();
        sut.Capacity = capacity + removedCount;
        sut.Fill(sut.Capacity);

        sut.Capacity = capacity;

        _created.Sum(static x => x.ReceivedCalls().Count()).Should().Be(removedCount);
    }

    [Fact]
    public void Fill_ShouldDisposeObjectOnce_WhenPoolGetsFullMeanwhile()
    {
        var rejected = Substitute.For<IDisposable>();
        var sut = CreateSut();
        sut.Capacity = 1;
        _policy.Create().Returns(_ =>
        {
            sut.Return(Substitute.For<IDisposable>());
            return rejected;
        });

        var actual = sut.Fill(1);

        using var scope = new AssertionScope();
        actual.Should().Be(0);
        rejected.Received(1).Dispose();
    }

    private IDisposable CreateObject()
    {
        var created = Substitute.For<IDisposable>();
        _created.Add(created);
        return created;
    }

    private HomeInventory.Domain.Primitives.Pools.DefaultObjectPool<IDisposable> CreateSut() => new(_policy);
}
