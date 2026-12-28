using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "AddAsyncDisposable disposes the factory later.")]
[SuppressMessage("Maintainability", "CA1515:Consider making public types internal", Justification = "Test")]
public sealed class FileLoggingTests : BaseTest
{
    private const string SerilogRequestLogging = "Serilog.AspNetCore.RequestLoggingMiddleware";
    private const string HostLoggerFactory = "HomeInventory.Web.Middleware.CorrelationIdMiddleware";
    private static readonly string _settingsFile = Path.Combine(AppContext.BaseDirectory, "appsettings.FileLogging.json");
    private readonly WebApplicationFactory<Api.AppBuilder> _appFactory = new();
    private readonly DirectoryInfo _directory = Directory.CreateDirectory("file-logging");

    public FileLoggingTests()
    {
        _directory.Delete(true);
        AddAsyncDisposable(_appFactory);
    }

    [Fact]
    public async Task Api_WritesEventsWithMachineName_ToLogFile()
    {
        await using var sut = CreateSut();

        sut.StartServer();

        await StopAndFlushAsync(sut);
        var events = await ReadEventsAsync();
        events.Select(static e => e.GetProperty("MachineName").GetString()).Should().NotBeEmpty()
            .And.AllBe(Environment.MachineName);
    }

    [Fact]
    public async Task Api_WritesOnlyItsOwnRequests_WhenAnotherHostRuns()
    {
        var ownRequest = new Uri("/own-request", UriKind.Relative);
        var otherRequest = new Uri("/other-request", UriKind.Relative);
        await using var sut = CreateSut();
        using var client = sut.CreateClient();
        using var otherClient = _appFactory.CreateClient();
        using var otherResponse = await otherClient.GetAsync(otherRequest, Cancellation.Token);

        using var response = await client.GetAsync(ownRequest, Cancellation.Token);

        await StopAndFlushAsync(sut);
        var events = await ReadEventsAsync();
        GetSources(events, ownRequest).Should().Contain(SerilogRequestLogging)
            .And.Contain(HostLoggerFactory);
        GetSources(events, otherRequest).Should().BeEmpty();
    }

    private WebApplicationFactory<Api.AppBuilder> CreateSut() =>
        _appFactory.WithWebHostBuilder(static builder =>
            builder.ConfigureAppConfiguration(static configuration => configuration.AddJsonFile(_settingsFile)));

    private static async Task StopAndFlushAsync(WebApplicationFactory<Api.AppBuilder> sut) => await sut.DisposeAsync();

    private async Task<IReadOnlyCollection<JsonElement>> ReadEventsAsync()
    {
        var file = _directory.GetFiles("log-*.json").Should().ContainSingle().Subject;
        var lines = await File.ReadAllLinesAsync(file.FullName, Cancellation.Token);
        return [.. lines.Select(static line => JsonSerializer.Deserialize<JsonElement>(line))];
    }

    private static IEnumerable<string?> GetSources(IEnumerable<JsonElement> events, Uri request) =>
        events
            .Where(e => e.TryGetProperty("RequestPath", out var path) && path.GetString() == request.OriginalString)
            .Select(static e => e.GetProperty("SourceContext").GetString());
}
