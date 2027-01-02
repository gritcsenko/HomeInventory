using System.IdentityModel.Tokens.Jwt;
using HomeInventory.Web.UserManagement.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HomeInventory.Tests.Systems.Authentication;

[UnitTest]
public sealed class JwtBearerLifetimeValidatorTests() : BaseTest<JwtBearerLifetimeValidatorTestsGivenContext>(static t => new(t))
{
    [Theory]
    [InlineData(-3, 3, true)]
    [InlineData(1, 3, true)]
    [InlineData(2, 3, false)]
    [InlineData(-3, -1, true)]
    [InlineData(-3, -2, false)]
    [InlineData(1, -1, false)]
    [InlineData(null, 3, true)]
    [InlineData(-3, null, false)]
    public void LifetimeValidator_Should_UseApplicationClock(int? clockSkewsToStart, int? clockSkewsToEnd, bool expected)
    {
        Given
            .Lifetime(out var lifetimeVar, clockSkewsToStart, clockSkewsToEnd)
            .Parameters(out var parametersVar)
            .Sut(out var sutVar, parametersVar);

        var then = When
            .Invoked(sutVar, lifetimeVar, parametersVar, static (sut, lifetime, parameters) => sut(lifetime.NotBefore, lifetime.Expires, new JwtSecurityToken(), parameters));

        then
            .Result(actual => actual.Should().Be(expected));
    }
}

public sealed class JwtBearerLifetimeValidatorTestsGivenContext : GivenContext<JwtBearerLifetimeValidatorTestsGivenContext, LifetimeValidator, TokenValidationParameters>
{
    private readonly JwtOptions _options;

    public JwtBearerLifetimeValidatorTestsGivenContext(BaseTest test)
        : base(test) =>
        _options = test.Fixture.Build<JwtOptions>()
            .With(static x => x.ClockSkew, TimeSpan.FromSeconds(Create<int>()))
            .Create();

    public JwtBearerLifetimeValidatorTestsGivenContext Lifetime(out IVariable<TokenLifetime> lifetime, int? clockSkewsToStart, int? clockSkewsToEnd) =>
        New(out lifetime, () => new(ToTime(clockSkewsToStart), ToTime(clockSkewsToEnd)));

    public JwtBearerLifetimeValidatorTestsGivenContext Parameters(out IVariable<TokenValidationParameters> parameters) =>
        New(out parameters, () =>
        {
            var bearerOptions = new JwtBearerOptions();
            new JwtBearerOptionsSetup(Options.Create(_options), DateTime).Configure(JwtBearerDefaults.AuthenticationScheme, bearerOptions);
            return bearerOptions.TokenValidationParameters;
        });

    protected override LifetimeValidator CreateSut(TokenValidationParameters arg) => arg.LifetimeValidator;

    private DateTime? ToTime(int? clockSkews) => clockSkews is { } value ? DateTime.GetUtcNow().UtcDateTime.Add(value * _options.ClockSkew) : null;
}

public sealed record TokenLifetime(DateTime? NotBefore, DateTime? Expires);
