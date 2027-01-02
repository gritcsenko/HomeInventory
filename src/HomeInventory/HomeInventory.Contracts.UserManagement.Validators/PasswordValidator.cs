using FluentValidation;
using FluentValidation.Validators;
using HomeInventory.Core;

namespace HomeInventory.Contracts.UserManagement.Validators;

internal sealed class PasswordValidator<T>(IEnumerable<IPasswordCharacterSet> requiredSets) : PropertyValidator<T, string?>
{
    private readonly IEnumerable<IPasswordCharacterSet> _requiredSets = [.. requiredSets];

    public override string Name => nameof(PasswordValidator<>);

    public override bool IsValid(ValidationContext<T> context, string? value) =>
        value == null
        || _requiredSets
            .Where(set => !set.ContainsAny(value))
            .ToOptional()
            .Select(set =>
            {
                context.MessageFormatter.AppendArgument("Category", set.Name);
                return false;
            })
            .IfNone(true);

    protected override string GetDefaultMessageTemplate(string errorCode) => "{PropertyName} must contain {Category} characters";
}
