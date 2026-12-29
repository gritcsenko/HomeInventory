using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class LanguageExtValidationAssertionsTests : BaseTest
{
    private const string _value = "value";
    private const string _errorMessage = "failure";

    private readonly Validation<Error, string> _success = _value;
    private readonly Validation<Error, string> _fail = Error.New(_errorMessage);

    [Fact]
    public void Be_ShouldPass_WhenSameValue()
    {
        var sut = _success.Should();

        Action action = () => sut.Be(_value);

        action.Should().NotThrow();
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenDifferentValue()
    {
        var sut = _success.Should();

        Action action = () => sut.Be("other");

        action.Should().Throw<XunitException>().WithMessage($"*to be Success \"other\", but found to be *{_value}*");
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenFail()
    {
        var sut = _fail.Should();

        Action action = () => sut.Be(_value);

        action.Should().Throw<XunitException>().WithMessage($"*to be Success \"{_value}\", but found to be *{_errorMessage}*");
    }

    [Fact]
    public void BeNull_ShouldFail_WhenNotNull()
    {
        var sut = _success.Should();

        Action action = () => sut.BeNull();

        action.Should().Throw<XunitException>();
    }
}
