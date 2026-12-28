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
    // HomeInventory.Api.csproj sets the same key for the container image.
    private const string LogPathKey = "Serilog:WriteTo:1:Args:configure:0:Args:path";
    private readonly WebApplicationFactory<Api.AppBuilder> _appFactory = new();

    public FileLoggingTests() => AddAsyncDisposable(_appFactory);

    [Fact]
    public async Task Api_WritesEventsWithMachineName_ToLogFile()
    {
        using var directory = new TemporaryDirectory();
        await using var sut = _appFactory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(configuration =>
                configuration.AddInMemoryCollection([new(LogPathKey, Path.Combine(directory.FullName, "log-.json"))])));

        sut.StartServer();

        // The Async sink writes its remaining events when the host is disposed.
        await sut.DisposeAsync();
        var file = Directory.GetFiles(directory.FullName, "log-*.json").Should().ContainSingle().Subject;
        var lines = await File.ReadAllLinesAsync(file, Cancellation.Token);
        lines.Select(ReadMachineName).Should().NotBeEmpty()
            .And.AllBe(Environment.MachineName);
    }

    private static string? ReadMachineName(string line)
    {
        using var logEvent = JsonDocument.Parse(line);
        return logEvent.RootElement.GetProperty("MachineName").GetString();
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory();

        public string FullName => _directory.FullName;

        public void Dispose() => _directory.Delete(true);
    }
}
