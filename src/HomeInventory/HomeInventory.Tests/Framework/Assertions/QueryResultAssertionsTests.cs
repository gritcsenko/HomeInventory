using HomeInventory.Application.Framework.Messaging;
using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class QueryResultAssertionsTests : BaseTest
{
    private const string _value = "value";
    private readonly string _errorMessage = TestDummyError.Fail.Message;

    private readonly IQueryResult<string> _success = QueryResult.From(_value);
    private readonly IQueryResult<string> _fail = QueryResult.From<string>(TestDummyError.Fail);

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
        const string expected = "other";
        var sut = _success.Should();

        Action action = () => sut.Be(expected);

        action.Should().Throw<XunitException>().WithMessage($"*to be Success \"{expected}\", but found to be *{_value}*");
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenFail()
    {
        var sut = _fail.Should();

        Action action = () => sut.Be(_value);

        action.Should().Throw<XunitException>().WithMessage($"*to be Success \"{_value}\", but found to be *{_errorMessage}*");
    }

    [Fact]
    public void BeSuccess_ShouldReportActual_WhenFail()
    {
        var sut = _fail.Should();

        Action action = () => sut.BeSuccess();

        action.Should().Throw<XunitException>().WithMessage($"*to be Success, but found to be *{_errorMessage}*");
    }

    [Fact]
    public void BeFail_ShouldReportActual_WhenSuccess()
    {
        var sut = _success.Should();

        Action action = () => sut.BeFail();

        action.Should().Throw<XunitException>().WithMessage($"*to be Fail, but found to be *{_value}*");
    }

    [Fact]
    public void BeNull_ShouldFail_WhenNotNull()
    {
        var sut = _success.Should();

        Action action = () => sut.BeNull();

        action.Should().Throw<XunitException>();
    }
}
