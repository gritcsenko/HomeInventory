using FluentValidation;
using FluentValidation.TestHelper;
using FsCheck;
using FsCheck.Xunit;
using HomeInventory.Contracts.UserManagement.Validators;

namespace HomeInventory.Tests.Validation;

[UnitTest]
public class PasswordValidatorPropertyTests : BaseTest
{
    [Property]
    public void Should_PassValidation_When_AnyTextSurroundsAllCategories(string? before, string? after)
    {
        var sut = CreateSut();

        var results = sut.TestValidate($"{before}0oO.{after}");

        results.ShouldNotHaveAnyValidationErrors();
    }

    [Property]
    public void Should_NotPassValidation_When_CategoryIsMissing(NonNull<string> text, MissingCategory missing)
    {
        var password = string.Concat($"{text.Get}0oO.".Where(c => GetCategory(c) != missing));
        var sut = CreateSut();

        var results = sut.TestValidate(password);

        results.ShouldHaveValidationErrorFor(static x => x);
    }

    public enum MissingCategory
    {
        Numeric,
        Uppercase,
        Lowercase,
        NonAlphanumeric,
    }

    private static MissingCategory? GetCategory(char value) => value switch
    {
        _ when char.IsDigit(value) => MissingCategory.Numeric,
        _ when char.IsUpper(value) => MissingCategory.Uppercase,
        _ when char.IsLower(value) => MissingCategory.Lowercase,
        _ when char.IsLetterOrDigit(value) => null,
        _ => MissingCategory.NonAlphanumeric,
    };

    private static InlineValidator<string> CreateSut()
    {
        var validator = new InlineValidator<string>();
        validator.RuleFor(static x => x).Password();
        return validator;
    }
}
