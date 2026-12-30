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
        var sut = Substitute.For<IDisposable>();

        var actual = sut.ToAsyncDisposable();

        await actual.DisposeAsync();
        sut.Received(1).Dispose();
    }
}
