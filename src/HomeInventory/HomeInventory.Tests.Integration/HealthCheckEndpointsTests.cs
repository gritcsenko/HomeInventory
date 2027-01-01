namespace HomeInventory.Tests.Integration;

public sealed class HealthCheckEndpointsTests(ITestOutputHelper testOutputHelper) : BaseIntegrationTest(testOutputHelper)
{
    [Theory]
    [InlineData("/health")]
    [InlineData("/health/ready")]
    [InlineData("/health/live")]
    public void Api_ShouldMapHealthCheck(string expected)
    {
        var endpoints = GetEndpoints();

        endpoints.Should().ContainSingle(e => e.RoutePattern.RawText == expected);
    }
}
