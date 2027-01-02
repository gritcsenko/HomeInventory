using FluentValidation.TestHelper;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Contracts.StorageManagement.Validators;

namespace HomeInventory.Tests.Validation;

[UnitTest]
public sealed class PutProductRequestValidatorTests() : BaseTest<PutProductRequestValidatorTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void Should_PassValidation()
    {
        Given
            .New<PutProductRequest>(out var requestVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, requestVar, static (sut, request) => sut.TestValidate(request));

        then
            .Result(static actual => actual.ShouldNotHaveAnyValidationErrors());
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Should_NotPassValidation_WhenProductIsMissing(string? product)
    {
        Given
            .Request(out var requestVar, request => request with { Product = product! })
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, requestVar, static (sut, request) => sut.TestValidate(request));

        then
            .Result(static actual => actual.ShouldHaveValidationErrorFor(static x => x.Product));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Should_NotPassValidation_WhenAmountIsNotPositive(decimal amount)
    {
        Given
            .Request(out var requestVar, request => request with { Amount = amount })
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, requestVar, static (sut, request) => sut.TestValidate(request));

        then
            .Result(static actual => actual.ShouldHaveValidationErrorFor(static x => x.Amount));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Should_NotPassValidation_WhenUnitIsMissing(string? unit)
    {
        Given
            .Request(out var requestVar, request => request with { Unit = unit! })
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, requestVar, static (sut, request) => sut.TestValidate(request));

        then
            .Result(static actual => actual.ShouldHaveValidationErrorFor(static x => x.Unit));
    }
}

public sealed class PutProductRequestValidatorTestsGivenContext(BaseTest test) : GivenContext<PutProductRequestValidatorTestsGivenContext>(test)
{
    public PutProductRequestValidatorTestsGivenContext Request(out IVariable<PutProductRequest> request, Func<PutProductRequest, PutProductRequest> change) =>
        New(out request, () => change(Create<PutProductRequest>()));

    internal PutProductRequestValidatorTestsGivenContext Sut(out IVariable<PutProductRequestValidator> sut) => New(out sut, static () => new());
}
