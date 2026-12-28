using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class ApiFactoryTests : BaseTest
{
    private readonly CountingApiFactory _sut = new();

    public ApiFactoryTests() => AddAsyncDisposable(_sut);

    [Fact]
    public async Task DisposeAsync_DoesNotCreateHost_WhenFactoryIsUnused()
    {
        await _sut.DisposeAsync();

        _sut.CreatedHosts.Should().Be(0);
    }

    [Fact]
    public async Task DisposeAsync_DoesNotThrow_WhenFactoryIsAlreadyDisposed()
    {
        _sut.StartServer();
        await _sut.DisposeAsync();

        var act = async () => await _sut.DisposeAsync();

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task DisposeAsync_WaitsForHealthReport_WhenApiIsStarted()
    {
        _sut.StartServer();
        var collected = _sut.Services.GetRequiredService<ReportInterceptor>().Collected;

        await _sut.DisposeAsync();

        collected.IsCompletedSuccessfully.Should().BeTrue();
    }

    private sealed class CountingApiFactory : ApiFactory<Api.AppBuilder>
    {
        public int CreatedHosts { get; private set; }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            CreatedHosts++;
            return base.CreateHost(builder);
        }
    }
}
