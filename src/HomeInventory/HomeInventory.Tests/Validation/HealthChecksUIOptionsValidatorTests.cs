using FluentValidation.TestHelper;
using HomeInventory.Web.Configuration;
using HomeInventory.Web.Configuration.Validation;

namespace HomeInventory.Tests.Validation;

[UnitTest]
public sealed class HealthChecksUIOptionsValidatorTests : BaseTest
{
    [Fact]
    public void Should_PassValidation_WhenIntervalIsPositive()
    {
        var options = new HealthChecksUIOptions { EvaluationTimeInSeconds = 1 };
        var sut = new HealthChecksUIOptionsValidator();

        var results = sut.TestValidate(options);

        results.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Should_NotPassValidation_WhenIntervalIsNotPositive(int seconds)
    {
        var options = new HealthChecksUIOptions { EvaluationTimeInSeconds = seconds };
        var sut = new HealthChecksUIOptionsValidator();

        var results = sut.TestValidate(options);

        results.ShouldHaveValidationErrorFor(static x => x.EvaluationTimeInSeconds);
    }
}
