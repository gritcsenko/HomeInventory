namespace HomeInventory.Tests.Framework.Customizations;

[UnitTest]
public class FixtureExtensionsTests : BaseTest
{
    [Fact]
    public void CustomizeUlid_GeneratesDistinctUlidsAtUnixEpoch()
    {
        Fixture.CustomizeUlid();

        var first = Fixture.Create<Ulid>();
        var second = Fixture.Create<Ulid>();

        first.ToString().Should().StartWith("0000000000");
        second.ToString().Should().StartWith("0000000000");
        second.Should().NotBe(first);
    }
}
