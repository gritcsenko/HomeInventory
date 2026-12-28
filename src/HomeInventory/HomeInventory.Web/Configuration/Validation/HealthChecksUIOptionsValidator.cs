using FluentValidation;

namespace HomeInventory.Web.Configuration.Validation;

internal sealed class HealthChecksUIOptionsValidator : AbstractValidator<HealthChecksUIOptions>
{
    public HealthChecksUIOptionsValidator() =>
        RuleFor(static x => x.EvaluationTimeInSeconds).GreaterThan(0);
}
