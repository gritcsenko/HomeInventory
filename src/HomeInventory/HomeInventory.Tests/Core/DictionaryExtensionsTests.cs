namespace HomeInventory.Tests.Core;

[UnitTest]
public sealed class DictionaryExtensionsTests : BaseTest
{
    [Fact]
    public void GetValueOrNone_ShouldReturnValue_WhenKeyExists()
    {
        var key = AutoFaker.Generate<string>();
        var expected = AutoFaker.Generate<Guid>();
        IReadOnlyDictionary<string, Guid> dictionary = new Dictionary<string, Guid> { [key] = expected };

        var actual = dictionary.GetValueOrNone(key);

        actual.Should().Be(expected);
    }

    [Fact]
    public void GetValueOrNone_ShouldReturnNone_WhenKeyIsMissing()
    {
        IReadOnlyDictionary<string, Guid> dictionary = new Dictionary<string, Guid> { [AutoFaker.Generate<string>()] = AutoFaker.Generate<Guid>() };

        var actual = dictionary.GetValueOrNone(AutoFaker.Generate<string>());

        actual.Should().BeNone();
    }

    [Fact]
    public void GetOrAdd_ShouldThrow_WhenExistingValueHasOtherType()
    {
        var key = AutoFaker.Generate<string>();
        var dictionary = new Dictionary<string, object> { [key] = AutoFaker.Generate<Guid>() };

        var act = () => dictionary.GetOrAdd(key, static _ => string.Empty);

        act.Should().Throw<InvalidCastException>();
    }

    [Fact]
    public void GetOrAdd_ShouldReturnExistingValue_WhenKeyExists()
    {
        var key = AutoFaker.Generate<string>();
        var expected = AutoFaker.Generate<string>();
        var dictionary = new Dictionary<string, object> { [key] = expected };

        var actual = dictionary.GetOrAdd(key, static _ => string.Empty);

        actual.Should().Be(expected);
    }

    [Fact]
    public void GetOrAdd_ShouldAddValue_WhenKeyIsMissing()
    {
        var key = AutoFaker.Generate<string>();
        var expected = AutoFaker.Generate<string>();
        var dictionary = new Dictionary<string, object>();

        var actual = dictionary.GetOrAdd(key, _ => expected);

        actual.Should().Be(expected);
        dictionary.Should().Contain(key, expected);
    }

    [Fact]
    public async Task GetOrAddAsync_ShouldThrow_WhenExistingValueHasOtherType()
    {
        var key = AutoFaker.Generate<string>();
        var dictionary = new Dictionary<string, object> { [key] = AutoFaker.Generate<Guid>() };

        var act = async () => await dictionary.GetOrAddAsync(key, static _ => Task.FromResult(string.Empty));

        await act.Should().ThrowAsync<InvalidCastException>();
    }

    [Fact]
    public async Task GetOrAddAsync_ShouldReturnExistingValue_WhenKeyExists()
    {
        var key = AutoFaker.Generate<string>();
        var expected = AutoFaker.Generate<string>();
        var dictionary = new Dictionary<string, object> { [key] = expected };

        var actual = await dictionary.GetOrAddAsync(key, static _ => Task.FromResult(string.Empty));

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task GetOrAddAsync_ShouldAddValue_WhenKeyIsMissing()
    {
        var key = AutoFaker.Generate<string>();
        var expected = AutoFaker.Generate<string>();
        var dictionary = new Dictionary<string, object>();

        var actual = await dictionary.GetOrAddAsync(key, _ => Task.FromResult(expected));

        actual.Should().Be(expected);
        dictionary.Should().Contain(key, expected);
    }
}
