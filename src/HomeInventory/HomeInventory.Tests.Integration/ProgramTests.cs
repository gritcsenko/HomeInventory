namespace HomeInventory.Tests.Integration;

[IntegrationTest]
public sealed class ProgramTests : BaseTest
{
    [Fact]
    public async Task Main_ReturnsNonZeroExitCode_WhenApiDoesNotStart()
    {
        string[] args = ["--JwtOptions:Secret="];

        var exitCode = await Api.Program.Main(args);

        exitCode.Should().NotBe(0);
    }
}
