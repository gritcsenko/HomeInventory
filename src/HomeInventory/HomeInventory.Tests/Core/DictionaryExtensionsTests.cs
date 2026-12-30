namespace HomeInventory.Tests.Core;

[UnitTest]
public sealed class DictionaryExtensionsTests : BaseTest
{
    [Fact]
    public void GetValueOrNone_ShouldReturnValue_WhenKeyExists()
    {
        var key = Fixture.Create<string>();
        var expected = Fixture.Create<Guid>();
        IReadOnlyDictionary<string, Guid> dictionary = new Dictionary<string, Guid> { [key] = expected };

        var actual = dictionary.GetValueOrNone(key);

        actual.Should().Be(expected);
    }

    [Fact]
    public void GetValueOrNone_ShouldReturnNone_WhenKeyIsMissing()
    {
        IReadOnlyDictionary<string, Guid> dictionary = new Dictionary<string, Guid> { [Fixture.Create<string>()] = Fixture.Create<Guid>() };

        var actual = dictionary.GetValueOrNone(Fixture.Create<string>());

        actual.Should().BeNone();
    }

    [Fact]
    public void GetOrAdd_ShouldNotKeepKey_WhenFactoryFails()
    {
        var expected = new InvalidOperationException(Fixture.Create<string>());
        Func<string, string> createValue = _ => throw expected;
        var dictionary = new Dictionary<string, object>();

        var act = () => dictionary.GetOrAdd(Fixture.Create<string>(), createValue);

        act.Should().Throw<InvalidOperationException>().Which.Should().BeSameAs(expected);
        dictionary.Should().BeEmpty();
    }

    [Fact]
    public void GetOrAdd_ShouldThrow_WhenExistingValueHasOtherType()
    {
        var key = Fixture.Create<string>();
        var dictionary = new Dictionary<string, object> { [key] = Fixture.Create<Guid>() };

        var act = () => dictionary.GetOrAdd(key, static _ => string.Empty);

        act.Should().Throw<InvalidCastException>();
    }

    [Fact]
    public void GetOrAdd_ShouldReturnExistingValue_WhenKeyExists()
    {
        var key = Fixture.Create<string>();
        var expected = Fixture.Create<string>();
        var dictionary = new Dictionary<string, object> { [key] = expected };

        var actual = dictionary.GetOrAdd(key, static _ => string.Empty);

        actual.Should().Be(expected);
    }

    [Fact]
    public void GetOrAdd_ShouldAddValue_WhenKeyIsMissing()
    {
        var key = Fixture.Create<string>();
        var expected = Fixture.Create<string>();
        var dictionary = new Dictionary<string, object>();

        var actual = dictionary.GetOrAdd(key, _ => expected);

        actual.Should().Be(expected);
        dictionary.Should().Contain(key, expected);
    }

    [Fact]
    public async Task GetOrAddAsync_ShouldThrow_WhenExistingValueHasOtherType()
    {
        var key = Fixture.Create<string>();
        var dictionary = new Dictionary<string, object> { [key] = Fixture.Create<Guid>() };

        var act = async () => await dictionary.GetOrAddAsync(key, static _ => Task.FromResult(string.Empty));

        await act.Should().ThrowAsync<InvalidCastException>();
    }

    [Fact]
    public async Task GetOrAddAsync_ShouldReturnExistingValue_WhenKeyExists()
    {
        var key = Fixture.Create<string>();
        var expected = Fixture.Create<string>();
        var dictionary = new Dictionary<string, object> { [key] = expected };

        var actual = await dictionary.GetOrAddAsync(key, static _ => Task.FromResult(string.Empty));

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task GetOrAddAsync_ShouldAddValue_WhenKeyIsMissing()
    {
        var key = Fixture.Create<string>();
        var expected = Fixture.Create<string>();
        var dictionary = new Dictionary<string, object>();

        var actual = await dictionary.GetOrAddAsync(key, _ => Task.FromResult(expected));

        actual.Should().Be(expected);
        dictionary.Should().Contain(key, expected);
    }
}
