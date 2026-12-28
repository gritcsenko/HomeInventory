using HomeInventory.Application.Framework.Messaging;
using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class QueryResultAssertionsTests : BaseTest
{
    private const string _value = "value";
    private const string _errorMessage = "failure";

    private readonly IQueryResult<string> _success = QueryResult.From(_value);
    private readonly IQueryResult<string> _fail = QueryResult.From<string>(Error.New(_errorMessage));

    [Fact]
    public void Be_ShouldPass_WhenSameValue()
    {
        Action action = () => _success.Should().Be(_value);

        action.Should().NotThrow();
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenDifferentValue()
    {
        Action action = () => _success.Should().Be("other");

        action.Should().Throw<XunitException>().WithMessage($"*to be Success \"other\", but found to be *{_value}*");
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenFail()
    {
        Action action = () => _fail.Should().Be(_value);

        action.Should().Throw<XunitException>().WithMessage($"*to be Success \"{_value}\", but found to be *{_errorMessage}*");
    }

    [Fact]
    public void BeSuccess_ShouldReportActual_WhenFail()
    {
        Action action = () => _fail.Should().BeSuccess();

        action.Should().Throw<XunitException>().WithMessage($"*to be Success, but found to be *{_errorMessage}*");
    }

    [Fact]
    public void BeFail_ShouldReportActual_WhenSuccess()
    {
        Action action = () => _success.Should().BeFail();

        action.Should().Throw<XunitException>().WithMessage($"*to be Fail, but found to be *{_value}*");
    }

    [Fact]
    public void BeNull_ShouldFail_WhenNotNull()
    {
        Action action = () => _success.Should().BeNull();

        action.Should().Throw<XunitException>();
    }
}
