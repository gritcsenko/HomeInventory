namespace HomeInventory.Tests.Framework;

[UnitTest]
public class BaseTestTests : BaseTest
{
    [Fact]
    public async Task Fixture_ShouldRepeatRandomPart_InSameTest()
    {
        await using var repeated = new BaseTestTests();
        Fixture.CustomizeUlid();
        repeated.Fixture.CustomizeUlid();

        var actual = Fixture.Create<Ulid>();

        actual.Random.Should().Equal(repeated.Fixture.Create<Ulid>().Random);
    }
}
