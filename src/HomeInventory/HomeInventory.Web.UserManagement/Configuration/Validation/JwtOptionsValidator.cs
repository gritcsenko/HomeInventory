using FluentValidation;

namespace HomeInventory.Web.UserManagement.Configuration.Validation;

internal sealed class JwtOptionsValidator : AbstractValidator<JwtOptions>
{
    /// <summary>
    /// The secret that earlier versions of the public appsettings.json contained. Anyone can sign tokens with it.
    /// </summary>
    internal const string PublicSecret = "Replace me and do not use this value at any cost in production";

    public JwtOptionsValidator()
    {
        RuleFor(static x => x.Secret).NotEmpty().NotEqual(PublicSecret).WithMessage("{PropertyName} is public. Set your own value.");
        RuleFor(static x => x.Issuer).NotEmpty();
        RuleFor(static x => x.Audience).NotEmpty();
        RuleFor(static x => x.Algorithm).NotEmpty();
        RuleFor(static x => x.Expiry).GreaterThan(TimeSpan.FromSeconds(1));
    }
}
