using HomeInventory.Web.UserManagement.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace HomeInventory.Tests.Systems.Authentication;

[UnitTest]
public class JwtBearerOptionsSetupTests : BaseTest
{
    [Fact]
    public void Configure_Should_SetupOptions()
    {
        var jwtOptions = AutoFaker.Generate<JwtOptions>();
        var sut = new JwtBearerOptionsSetup(Options.Create(jwtOptions));
        var bearerOptions = new JwtBearerOptions();

        sut.Configure(JwtBearerDefaults.AuthenticationScheme, bearerOptions);

        using var scope = new AssertionScope();
        JwtOptions.Section.ToString().Should().Be(nameof(JwtOptions));
        var parameters = bearerOptions.TokenValidationParameters;
        parameters.Should().NotBeNull();
        parameters.ValidateLifetime.Should().BeTrue();
        parameters.ValidateIssuer.Should().BeTrue();
        parameters.ValidIssuers.Should().BeEquivalentTo(jwtOptions.Issuer);
        parameters.ValidateAudience.Should().BeTrue();
        parameters.ValidAudiences.Should().BeEquivalentTo(jwtOptions.Audience);
        parameters.ValidateIssuerSigningKey.Should().BeTrue();
        parameters.IssuerSigningKey.Should().Be(jwtOptions.CreateSecurityKey());
        parameters.ValidAlgorithms.Should().BeEquivalentTo(jwtOptions.Algorithm);
    }

    [Fact]
    public void Configure_Should_KeepOptions_OfAnotherScheme()
    {
        var sut = new JwtBearerOptionsSetup(Options.Create(AutoFaker.Generate<JwtOptions>()));
        var bearerOptions = new JwtBearerOptions();
        var expected = bearerOptions.TokenValidationParameters;

        sut.Configure(AutoFaker.Generate<string>(), bearerOptions);

        bearerOptions.TokenValidationParameters.Should().BeSameAs(expected);
    }

    [Fact]
    public void Configure_Should_KeepOptions_WithoutScheme()
    {
        var sut = new JwtBearerOptionsSetup(Options.Create(AutoFaker.Generate<JwtOptions>()));
        var bearerOptions = new JwtBearerOptions();
        var expected = bearerOptions.TokenValidationParameters;

        sut.Configure(bearerOptions);

        bearerOptions.TokenValidationParameters.Should().BeSameAs(expected);
    }
}
