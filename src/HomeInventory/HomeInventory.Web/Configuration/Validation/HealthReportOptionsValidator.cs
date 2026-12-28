using FluentValidation;

namespace HomeInventory.Web.Configuration.Validation;

internal sealed class HealthReportOptionsValidator : AbstractValidator<HealthReportOptions>
{
    public HealthReportOptionsValidator() =>
        RuleFor(static x => x.Interval).GreaterThanOrEqualTo(TimeSpan.FromSeconds(1));
}
