using FluentValidation;

namespace HomeInventory.Contracts.StorageManagement.Validators;

internal sealed class PutProductRequestValidator : AbstractValidator<PutProductRequest>
{
    public PutProductRequestValidator()
    {
        RuleFor(static x => x.Product).NotEmpty();

        RuleFor(static x => x.Amount).GreaterThan(0);

        RuleFor(static x => x.Unit).NotEmpty();
    }
}
