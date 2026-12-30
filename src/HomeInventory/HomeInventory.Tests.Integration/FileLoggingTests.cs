using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using HomeInventory.Tests.Framework.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Core;
using Serilog.Events;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class FileLoggingTests : BaseTest
{
    private const string SerilogRequestLogging = "Serilog.AspNetCore.RequestLoggingMiddleware";
    private const string HostLoggerFactory = "HomeInventory.Web.Middleware.CorrelationIdMiddleware";
    private static readonly TimeSpan _logClosingTimeout = TimeSpan.FromSeconds(30);
    private static readonly string _settingsFile = Path.Combine(AppContext.BaseDirectory, "appsettings.FileLogging.json");
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();
    private readonly DirectoryInfo _directory = Directory.CreateDirectory("file-logging");

    public FileLoggingTests()
    {
        _directory.Delete(true);
        AddAsyncDisposable(_appFactory);
    }

    [Fact]
    public async Task Api_WritesEventsWithMachineName_ToLogFile()
    {
        await using var sut = new FileLoggingApiFactory();

        sut.StartServer();

        await StopAndFlushAsync(sut);
        var events = await ReadEventsAsync();
        events.Select(static e => e.GetProperty("MachineName").GetString()).Should().NotBeEmpty()
            .And.AllBe(Environment.MachineName);
    }

    [Fact]
    public async Task Api_WritesOnlyItsOwnRequests_WhenAnotherHostRuns()
    {
        const string ownRequest = "/own-request";
        const string otherRequest = "/other-request";
        await using var sut = new FileLoggingApiFactory();
        using var client = sut.CreateClient();
        using var otherClient = _appFactory.CreateClient();
        using var otherResponse = await otherClient.Request(otherRequest).AllowAnyHttpStatus().GetAsync(Cancellation.Token);

        using var response = await client.Request(ownRequest).AllowAnyHttpStatus().GetAsync(Cancellation.Token);

        await StopAndFlushAsync(sut);
        var events = await ReadEventsAsync();
        GetSources(events, ownRequest).Should().Contain(SerilogRequestLogging)
            .And.Contain(HostLoggerFactory);
        GetSources(events, otherRequest).Should().BeEmpty();
    }

    private async Task StopAndFlushAsync(FileLoggingApiFactory sut)
    {
        await sut.DisposeAsync();
        await sut.LogClosed.WaitAsync(_logClosingTimeout, Cancellation.Token);
    }

    private async Task<IReadOnlyCollection<JsonElement>> ReadEventsAsync()
    {
        var file = _directory.GetFiles("log-*.json").Should().ContainSingle().Subject;
        var lines = await File.ReadAllLinesAsync(file.FullName, Cancellation.Token);
        return [.. lines.Select(static line => JsonSerializer.Deserialize<JsonElement>(line))];
    }

    private static IEnumerable<string?> GetSources(IEnumerable<JsonElement> events, string request) =>
        events
            .Where(e => e.TryGetProperty("RequestPath", out var path) && path.GetString() == request)
            .Select(static e => e.GetProperty("SourceContext").GetString());

    private sealed class FileLoggingApiFactory : ApiFactory<Api.AppBuilder>
    {
        private readonly LastSink _lastSink = new();

        /// <summary>
        /// Completes when the log file is written. The API and the test both dispose the host,
        /// and only the first of them waits for the logger, so <see cref="IAsyncDisposable.DisposeAsync"/> can return earlier.
        /// </summary>
        public Task LogClosed => _lastSink.Disposed;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureAppConfiguration(static configuration => configuration.AddJsonFile(_settingsFile));
            builder.ConfigureServices(services => services.AddSingleton<ILogEventSink>(_lastSink));
        }
    }

    /// <summary>
    /// The logger disposes its sinks in the order they were added, and sinks from services are added after the configured ones.
    /// </summary>
    private sealed class LastSink : ILogEventSink, IDisposable
    {
        private readonly TaskCompletionSource _disposed = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Disposed => _disposed.Task;

        public void Emit(LogEvent logEvent)
        {
        }

        public void Dispose() => _disposed.TrySetResult();
    }
}
