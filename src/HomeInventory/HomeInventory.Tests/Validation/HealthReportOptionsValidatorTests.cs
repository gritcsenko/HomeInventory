using FluentValidation.TestHelper;
using HomeInventory.Web.Configuration;
using HomeInventory.Web.Configuration.Validation;

namespace HomeInventory.Tests.Validation;

[UnitTest]
public sealed class HealthReportOptionsValidatorTests : BaseTest
{
    [Fact]
    public void Should_PassValidation_WhenIntervalIsOneSecond()
    {
        var options = new HealthReportOptions { Interval = TimeSpan.FromSeconds(1) };
        var sut = new HealthReportOptionsValidator();

        var results = sut.TestValidate(options);

        results.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_NotPassValidation_WhenIntervalIsShorterThanOneSecond()
    {
        var options = new HealthReportOptions { Interval = TimeSpan.FromMilliseconds(999) };
        var sut = new HealthReportOptionsValidator();

        var results = sut.TestValidate(options);

        results.ShouldHaveValidationErrorFor(static x => x.Interval);
    }
}
