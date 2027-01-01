using System.Globalization;
using System.Net.Mail;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Framework.Customizations;

[UnitTest]
public class FixtureExtensionsTests : BaseTest
{
    [Fact]
    public void CustomizeUlid_ShouldGenerateDistinctUlids_AtCurrentTime()
    {
        var start = DateTime.GetUtcNow().DropSubSeconds();
        Fixture.CustomizeUlid();

        var actual = Fixture.CreateMany<Ulid>().ToArray();

        actual.Should().OnlyHaveUniqueItems()
            .And.AllSatisfy(x => x.Time.Should().BeOnOrAfter(start).And.BeOnOrBefore(TimeProvider.System.GetUtcNow()));
    }

    [Fact]
    public void CustomizeId_ShouldUseTimeStamp()
    {
        var timeStamp = DateTimeOffset.FromUnixTimeSeconds(Fixture.Create<int>());
        Fixture.CustomizeId<UserId>(timeStamp);

        var actual = Fixture.Create<UserId>();

        actual.Value.Time.Should().Be(timeStamp);
    }

    [Fact]
    public void CustomizeDecimal_ShouldGenerateMoreDigits_ThanDoubleKeeps()
    {
        Fixture.CustomizeDecimal();

        var actual = Fixture.Create<decimal>();

        actual.Should().NotBe((decimal)(double)actual);
    }

    [Fact]
    public void CustomizeEmail_ShouldUseTimeStamp()
    {
        var timeStamp = DateTimeOffset.FromUnixTimeSeconds(Fixture.Create<int>());
        Fixture.CustomizeEmail(timeStamp);

        var actual = Fixture.Create<Email>();

        Ulid.Parse(new MailAddress(actual.Value).User[^26..], CultureInfo.InvariantCulture).Time.Should().Be(timeStamp);
    }
}
