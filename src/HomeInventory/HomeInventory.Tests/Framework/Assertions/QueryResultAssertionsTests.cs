using HomeInventory.Application.Framework.Messaging;
using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class QueryResultAssertionsTests() : BaseTest<QueryResultAssertionsTestsGivenContext>(static t => new(t))
{
    private static readonly string _value = Guid.NewGuid().ToString();
    private static readonly string _other = Guid.NewGuid().ToString();

    [Fact]
    public void Be_ShouldPass_WhenSameValue()
    {
        Given
            .New(out var resultVar, static () => QueryResult.From(_value))
            .Sut(out var sutVar, resultVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Be(_value));

        then
            .Result(resultVar, static (actual, result) => actual.And.Subject.Should().BeSameAs(result));
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenDifferentValue()
    {
        Given
            .New(out var resultVar, static () => QueryResult.From(_value))
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.Be(_other));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*to be Success \"{_other}\", but found to be *{_value}*"));
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenFail()
    {
        Given
            .New(out var resultVar, static () => QueryResult.From<string>(TestDummyError.Fail))
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.Be(_value));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*to be Success \"{_value}\", but found to be *{TestDummyError.Fail.Message}*"));
    }

    [Fact]
    public void BeSuccess_ShouldReportActual_WhenFail()
    {
        Given
            .New(out var resultVar, static () => QueryResult.From<string>(TestDummyError.Fail))
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeSuccess());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*to be Success, but found to be *{TestDummyError.Fail.Message}*"));
    }

    [Fact]
    public void BeFail_ShouldReportActual_WhenSuccess()
    {
        Given
            .New(out var resultVar, static () => QueryResult.From(_value))
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeFail());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*to be Fail, but found to be *{_value}*"));
    }

    [Fact]
    public void BeNull_ShouldFail_WhenNotNull()
    {
        Given
            .New(out var resultVar, static () => QueryResult.From(_value))
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeNull());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }
}

public sealed class QueryResultAssertionsTestsGivenContext(BaseTest test) : GivenContext<QueryResultAssertionsTestsGivenContext, QueryResultAssertions<string>, IQueryResult<string>>(test)
{
    protected override QueryResultAssertions<string> CreateSut(IQueryResult<string> arg) => arg.Should();
}
