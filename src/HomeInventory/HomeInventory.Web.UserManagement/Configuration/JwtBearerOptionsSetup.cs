using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HomeInventory.Web.UserManagement.Configuration;

internal class JwtBearerOptionsSetup(IOptions<JwtOptions> optionsAccessor, TimeProvider timeProvider) : IConfigureNamedOptions<JwtBearerOptions>
{
    private readonly JwtOptions _jwtOptions = optionsAccessor.Value;
    private readonly TimeProvider _timeProvider = timeProvider;

    public void Configure(JwtBearerOptions options) => Configure(Options.DefaultName, options);

    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name == JwtBearerDefaults.AuthenticationScheme)
        {
            options.TokenValidationParameters = CreateTokenValidationParameters();
        }
    }

    private TokenValidationParameters CreateTokenValidationParameters() => new()
    {
        ValidateLifetime = true,
        LifetimeValidator = IsLifetimeValid,

        ValidateIssuer = true,
        ValidIssuers = [_jwtOptions.Issuer],

        ValidateAudience = true,
        ValidAudiences = [_jwtOptions.Audience],

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = _jwtOptions.CreateSecurityKey(),

        ValidAlgorithms = [_jwtOptions.Algorithm],

        ClockSkew = _jwtOptions.ClockSkew,
    };

    private bool IsLifetimeValid(DateTime? notBefore, DateTime? expires, SecurityToken securityToken, TokenValidationParameters validationParameters)
    {
        var utcNow = _timeProvider.GetUtcNow().UtcDateTime;
        var earliestEnd = utcNow.Subtract(validationParameters.ClockSkew);
        var latestStart = utcNow.Add(validationParameters.ClockSkew);
        return expires is { } end
            && end >= earliestEnd
            && (notBefore is not { } start || (start <= latestStart && start <= end));
    }
}
