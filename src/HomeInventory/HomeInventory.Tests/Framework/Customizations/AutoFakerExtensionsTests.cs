using System.Globalization;
using System.Net.Mail;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Contracts.UserManagement.Validators;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.UserManagement.Models;
using HomeInventory.Web.UserManagement.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace HomeInventory.Tests.Framework.Customizations;

[UnitTest]
public class AutoFakerExtensionsTests : BaseTest
{
    [Fact]
    public void CustomizeUlid_GeneratesDistinctUlidsAtUnixEpoch()
    {
        AutoFaker.CustomizeUlid();

        var first = AutoFaker.Generate<Ulid>();
        var second = AutoFaker.Generate<Ulid>();

        first.ToString().Should().StartWith("0000000000");
        second.ToString().Should().StartWith("0000000000");
        second.Should().NotBe(first);
    }

    [Fact]
    public void CustomizeId_ShouldUseTimeStamp()
    {
        var timeStamp = DateTimeOffset.FromUnixTimeSeconds(AutoFaker.Faker.Random.Int(0));
        AutoFaker.CustomizeId<UserId>(timeStamp);

        var actual = AutoFaker.Generate<UserId>();

        actual.Value.Time.Should().Be(timeStamp);
    }

    [Fact]
    public void CustomizeEmail_ShouldUseTimeStamp()
    {
        var timeStamp = DateTimeOffset.FromUnixTimeSeconds(AutoFaker.Faker.Random.Int(0));
        AutoFaker.CustomizeEmail(timeStamp);

        var actual = AutoFaker.Generate<Email>();

        Ulid.Parse(new MailAddress(actual.Value).User[^26..], CultureInfo.InvariantCulture).Time.Should().Be(timeStamp);
    }

    [Fact]
    public void CustomizeApiBehaviorOptions_ShouldNotSetResponseFactory()
    {
        AutoFaker.CustomizeApiBehaviorOptions();

        var actual = AutoFaker.Generate<ApiBehaviorOptions>();

        actual.InvalidModelStateResponseFactory.Should().BeNull();
    }

    [Fact]
    public async Task CustomizeConventions_ShouldGenerateValidRequest()
    {
        AutoFaker.CustomizeConventions();
        var request = AutoFaker.Generate<RegisterRequest>();
        var validator = new RegisterRequestValidator();

        var actual = await validator.ValidateAsync(request, Cancellation.Token);

        actual.Errors.Should().BeEmpty();
    }

    [Fact]
    public void CustomizeConventions_ShouldGenerateUrls()
    {
        AutoFaker.CustomizeConventions();

        var actual = AutoFaker.Generate<JwtOptions>();

        new[] { actual.Issuer, actual.Audience }.Should().AllSatisfy(static x => Uri.IsWellFormedUriString(x, UriKind.Absolute).Should().BeTrue());
    }

    [Fact]
    public void CustomizeConventions_ShouldGenerateSentences()
    {
        AutoFaker.CustomizeConventions();

        var actual = AutoFaker.Generate<ProblemDetails>();

        new[] { actual.Title, actual.Detail }.Should().AllSatisfy(static x => x.Should().Contain(" ").And.EndWith("."));
    }

    [Fact]
    public void CustomizeConventions_ShouldGenerateDistinctStrings()
    {
        const int count = 1000;
        AutoFaker.CustomizeConventions();

        var actual = AutoFaker.Generate<string>(count);

        actual.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void CustomizeConventions_ShouldSubstituteInterfaces()
    {
        AutoFaker.CustomizeConventions();

        var actual = AutoFaker.Generate<IIdSupplier<Ulid>>();

        actual.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public void CustomizeFromFactory_ShouldApply_WhenTypeWasGeneratedBefore()
    {
        var expected = AutoFaker.Generate<string>();
        AutoFaker.CustomizeFromFactory(() => expected);

        var actual = AutoFaker.Generate<string>();

        actual.Should().Be(expected);
    }

    [Fact]
    public void For_ShouldNotShareRules()
    {
        AutoFaker.CustomizeId<UserId>();
        AutoFaker.For<UserModel>().RuleFor(static x => x.Id, AutoFaker.Generate<UserId>()).Generate();

        var actual = AutoFaker.Generate<UserModel>();

        actual.Id.Should().NotBeNull();
    }
}
