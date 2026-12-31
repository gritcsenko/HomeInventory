using HomeInventory.Domain.Primitives.Pools;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class KeyedObjectPoolTests : BaseTest
{
    [Fact]
    public void Keys_ShouldBeEmpty_AfterCreation()
    {
        var sut = CreateSut();

        var actual = sut.Keys;

        actual.Should().BeEmpty();
    }

    [Fact]
    public void Keys_ShouldContainKey_AfterGetPool()
    {
        var key = Fixture.Create<string>();
        var sut = CreateSut();
        _ = sut.GetPool(key);

        var actual = sut.Keys;

        actual.Should().ContainSingle().Which.Should().Be(key);
    }

    [Fact]
    public void GetPool_ShouldReturnSamePool_WhenKeyIsSame()
    {
        var key = Fixture.Create<string>();
        var sut = CreateSut();
        var expected = sut.GetPool(key);

        var actual = sut.GetPool(key);

        actual.Should().BeSameAs(expected);
    }

    [Fact]
    public void GetPool_ShouldReturnOtherPool_WhenKeyIsDifferent()
    {
        var sut = CreateSut();
        var other = sut.GetPool(Fixture.Create<string>());

        var actual = sut.GetPool(Fixture.Create<string>());

        actual.Should().NotBeSameAs(other);
    }

    [Fact]
    public void Count_ShouldBeSumOfAllPools()
    {
        var first = Fixture.Create<int>();
        var second = Fixture.Create<int>();
        var sut = CreateSut();
        sut.GetPool(Fixture.Create<string>()).FillWithCapacity(first);
        sut.GetPool(Fixture.Create<string>()).FillWithCapacity(second);

        var actual = sut.Count;

        actual.Should().Be(first + second);
    }

    [Fact]
    public void Clear_ShouldClearAllPools()
    {
        var sut = CreateSut();
        sut.GetPool(Fixture.Create<string>()).FillWithCapacity(Fixture.Create<int>());
        sut.GetPool(Fixture.Create<string>()).FillWithCapacity(Fixture.Create<int>());

        sut.Clear();

        sut.Count.Should().Be(0);
    }

    [Fact]
    public void GetPool_ShouldReturnSamePool_WhenKeyIsEnum()
    {
        var key = Fixture.Create<DayOfWeek>();
        var sut = CreateSut<DayOfWeek>();
        var expected = sut.GetPool(key);

        var actual = sut.GetPool(key);

        actual.Should().BeSameAs(expected);
    }

    private static KeyedObjectPool<string, object> CreateSut() => CreateSut<string>();

    private static KeyedObjectPool<TKey, object> CreateSut<TKey>()
        where TKey : notnull =>
        new(new TestKeyedPoolProvider<TKey>(DefaultPoolProvider.Instance), DefaultPooledObjectPolicy<object>.Instance);


    private sealed class TestKeyedPoolProvider<TKey>(IPoolProvider parentProvider) : IKeyedPoolProvider<TKey>
        where TKey : notnull
    {
        private readonly IPoolProvider _parentProvider = parentProvider;

        public IObjectPool<T> Create<T>(TKey key, Microsoft.Extensions.ObjectPool.IPooledObjectPolicy<T> policy)
            where T : class =>
            _parentProvider.Create(policy);
    }
}

file static class Extensions
{
    extension<T>(IObjectPool<T> pool)
        where T : class
    {
        public void FillWithCapacity(int count)
        {
            pool.Capacity = count;
            pool.Fill(count);
        }
    }
}
