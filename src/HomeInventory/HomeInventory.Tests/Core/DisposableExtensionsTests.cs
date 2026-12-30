namespace HomeInventory.Tests.Core;

[UnitTest]
public sealed class DisposableExtensionsTests
{
    [Fact]
    public async Task ToAsyncDisposable_ShouldReturnSameObject_WhenAlreadyAsync()
    {
        await using var sut = new MemoryStream();

        var actual = sut.ToAsyncDisposable();

        actual.Should().BeSameAs(sut);
    }

    [Fact]
    public async Task ToAsyncDisposable_ShouldDisposeObject_WhenNotAsync()
    {
        var disposable = Substitute.For<IDisposable>();
        var sut = disposable.ToAsyncDisposable();

        await sut.DisposeAsync();

        disposable.Received(1).Dispose();
    }
}
