using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class DefaultObjectPoolTests : BaseTest
{
    private readonly IPooledObjectPolicy<object> _policy = Substitute.For<IPooledObjectPolicy<object>>();

    public DefaultObjectPoolTests()
    {
        _policy.Create().Returns(_ => Fixture.Create<object>());
        _policy.Return(Arg.Any<object>()).Returns(true);
    }

    [Fact]
    public void Count_ShouldBeZero_AfterCreation()
    {
        var sut = CreateSut();

        sut.Count.Should().Be(0);
    }

    [Fact]
    public void Count_ShouldBeZero_AfterCreationWithDefault()
    {
        var sut = CreateSutWithDefault();

        sut.Count.Should().Be(0);
    }

    [Fact]
    public void Count_ShouldBeExpected_AfterFill()
    {
        var expected = Fixture.Create<int>();
        var sut = CreateSut();
        sut.Capacity = expected;

        sut.Fill(expected);

        sut.Count.Should().Be(expected);
    }

    [Fact]
    public void Count_ShouldBeExpected_AfterFillWithDefault()
    {
        var expected = Fixture.Create<int>();
        var sut = CreateSutWithDefault();
        sut.Capacity = expected;

        sut.Fill(expected);

        sut.Count.Should().Be(expected);
    }

    [Fact]
    public void Count_ShouldBeZero_AfterFillAndClear()
    {
        var sut = CreateSut();
        sut.Fill(Fixture.Create<int>());

        sut.Clear();

        sut.Count.Should().Be(0);
    }

    [Fact]
    public void Get_ShouldReturnExpected_AfterCreation()
    {
        var expected = Fixture.Create<object>();
        _policy.Create().Returns(_ => expected);
        var sut = CreateSut();

        var actual = sut.Get();

        actual.Should().Be(expected);
    }

    [Fact]
    public void Get_ShouldReturnExpected_AfterOneReturn()
    {
        _policy.Create().Returns(_ => Fixture.Create<object>(), _ => throw new InvalidOperationException("Not expected call"));
        var sut = CreateSut();
        var expected = sut.Get();
        sut.Return(expected);

        var actual = sut.Get();

        actual.Should().Be(expected);
    }

    [Fact]
    public void Get_ShouldNotChangeCount_AfterCall()
    {
        var sut = CreateSut();
        var expected = sut.Count;

        _ = sut.Get();

        sut.Count.Should().Be(expected);
    }

    [Fact]
    public void Return_ShouldIncreaseCount_AfterCall()
    {
        var sut = CreateSut();
        var expected = sut.Count + 1;

        sut.Return(Fixture.Create<object>());

        sut.Count.Should().Be(expected);
    }

    [Fact]
    public void Return_ShouldCallPolicyReturn_DuringCall()
    {
        var sut = CreateSut();
        var expected = Fixture.Create<object>();
        var returnCalled = false;
        object? returnArg = null;
        _policy
            .When(a => a.Return(Arg.Any<object>()))
            .Do(ci =>
            {
                returnCalled = true;
                returnArg = ci.Arg<object>();
            });

        sut.Return(expected);

        returnCalled.Should().BeTrue();
        returnArg.Should().Be(expected);
    }

    [Fact]
    public void Get_ShouldCreateNewObjects_WhenCreatedWithDefault()
    {
        var sut = CreateSutWithDefault();
        var first = sut.Get();

        var actual = sut.Get();

        actual.Should().NotBeSameAs(first);
    }

    [Fact]
    public void Return_ShouldNotStoreObject_WhenPolicyThrows()
    {
        _policy
            .When(static a => a.Return(Arg.Any<object>()))
            .Throw<InvalidOperationException>();
        var sut = CreateSut();

        var act = () => sut.Return(Fixture.Create<object>());

        act.Should().ThrowExactly<InvalidOperationException>();
        sut.Count.Should().Be(0);
    }

    [Fact]
    public void Return_ShouldNotStoreObject_WhenPolicyRejectsIt()
    {
        _policy.Return(Arg.Any<object>()).Returns(false);
        var sut = CreateSut();

        sut.Return(Fixture.Create<object>());

        sut.Count.Should().Be(0);
    }

    [Fact]
    public void Return_ShouldStoreObject_WhenCreatedWithDefault()
    {
        var expected = Fixture.Create<object>();
        var sut = CreateSutWithDefault();
        sut.Return(expected);

        var actual = sut.Get();

        actual.Should().BeSameAs(expected);
    }

    [Fact]
    public void Get_ShouldReturnSameObjects_AfterSeveralReturns()
    {
        var expected = Fixture.CreateMany<object>().ToArray();
        var sut = CreateSut();
        Array.ForEach(expected, sut.Return);

        var actual = expected.Select(_ => sut.Get()).ToArray();

        actual.Should().OnlyHaveUniqueItems().And.BeSubsetOf(expected);
    }

    [Fact]
    public void Clear_ShouldRemoveObject_WhenPoolHasOneObject()
    {
        var sut = CreateSut();
        sut.Return(Fixture.Create<object>());

        sut.Clear();

        sut.Count.Should().Be(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Capacity_ShouldThrow_WhenNotPositive(int capacity)
    {
        var sut = CreateSut();

        var act = () => sut.Capacity = capacity;

        act.Should().ThrowExactly<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Capacity_ShouldRemoveExcessObjects_WhenLowered()
    {
        var expected = Fixture.Create<int>();
        var sut = CreateSut();
        sut.Capacity = expected + Fixture.Create<int>();
        sut.Fill(sut.Capacity);

        sut.Capacity = expected;

        sut.Count.Should().Be(expected);
    }

    [Fact]
    public void Return_ShouldNotExceedCapacity_WhenPoolIsFull()
    {
        var expected = Fixture.Create<int>();
        var sut = CreateSut();
        sut.Capacity = expected;
        sut.Fill(expected);

        sut.Return(Fixture.Create<object>());

        sut.Count.Should().Be(expected);
    }

    [Fact]
    public void Fill_ShouldReturnAddedCount_WhenPoolIsPartlyFilled()
    {
        var expected = Fixture.Create<int>();
        var sut = CreateSut();
        sut.Capacity = expected + 1;
        sut.Fill(1);

        var actual = sut.Fill(sut.Capacity);

        actual.Should().Be(expected);
    }

    [Fact]
    public void Fill_ShouldCreateOnlyObjectsThatFit()
    {
        var expected = Fixture.Create<int>();
        var sut = CreateSut();
        sut.Capacity = expected;

        sut.Fill(expected + Fixture.Create<int>());

        _policy.Received(expected).Create();
    }

    private HomeInventory.Domain.Primitives.Pools.DefaultObjectPool<object> CreateSut() => new(_policy);

    private static HomeInventory.Domain.Primitives.Pools.DefaultObjectPool<object> CreateSutWithDefault() => new();
}
