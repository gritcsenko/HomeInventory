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
    private static readonly string _settingsFile = Path.Combine(AppContext.BaseDirectory, "appsettings.FileLogging.json");
    private readonly WebApplicationFactory<Api.AppBuilder> _appFactory = new();

    public FileLoggingTests() => AddAsyncDisposable(_appFactory);

    [Fact]
    public async Task Api_WritesEventsWithMachineName_ToLogFile()
    {
        var directory = Directory.CreateDirectory("file-logging");
        directory.Delete(true);
        await using var sut = _appFactory.WithWebHostBuilder(static builder =>
            builder.ConfigureAppConfiguration(static configuration => configuration.AddJsonFile(_settingsFile)));

        sut.StartServer();

        // The Async sink writes its remaining events when the host is disposed.
        await sut.DisposeAsync();
        var file = directory.GetFiles("log-*.json").Should().ContainSingle().Subject;
        var lines = await File.ReadAllLinesAsync(file.FullName, Cancellation.Token);
        lines.Select(ReadMachineName).Should().NotBeEmpty()
            .And.AllBe(Environment.MachineName);
    }

    private static string? ReadMachineName(string line)
    {
        using var logEvent = JsonDocument.Parse(line);
        return logEvent.RootElement.GetProperty("MachineName").GetString();
    }
}
