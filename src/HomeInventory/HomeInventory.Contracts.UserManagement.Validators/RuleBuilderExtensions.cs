using FluentValidation;

namespace HomeInventory.Contracts.UserManagement.Validators;

internal static class RuleBuilderExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> Password(Action<PasswordValidatorOptions>? setOptions = null)
        {
            var options = new PasswordValidatorOptions();
            setOptions?.Invoke(options);
            var validator = new PasswordValidator<T>(options.GetCharacterSets());
            return ruleBuilder.SetValidator(validator);
        }
    }
}
