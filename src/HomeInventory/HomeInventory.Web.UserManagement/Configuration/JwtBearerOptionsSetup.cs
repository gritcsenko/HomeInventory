using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HomeInventory.Web.UserManagement.Configuration;

internal class JwtBearerOptionsSetup(IOptions<JwtOptions> optionsAccessor) : IConfigureNamedOptions<JwtBearerOptions>
{
    private readonly JwtOptions _jwtOptions = optionsAccessor.Value;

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

        ValidateIssuer = true,
        ValidIssuers = [_jwtOptions.Issuer],

        ValidateAudience = true,
        ValidAudiences = [_jwtOptions.Audience],

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = _jwtOptions.CreateSecurityKey(),

        ValidAlgorithms = [_jwtOptions.Algorithm],

        ClockSkew = _jwtOptions.ClockSkew,
    };
}
