using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public sealed class ResultAssertionsTests() : BaseTest<ResultAssertionsTestsGivenContext>(static t => new(t))
{
    private static readonly Guid _value = Guid.NewGuid();
    private static readonly Guid _other = Guid.NewGuid();
    private static readonly Error _error = new TestDummyError(Guid.NewGuid().ToString());

    [Fact]
    public void Be_ShouldPass_WhenSameValue()
    {
        Given
            .New<Result<Guid>>(out var resultVar, static () => _value)
            .Sut(out var sutVar, resultVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Be(_value));

        then
            .Result(static actual => actual.And.Subject.Value.Should().Be(_value));
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenDifferentValue()
    {
        Given
            .New<Result<Guid>>(out var resultVar, static () => _value)
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.Be(_other));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*{_other}*{_value}*"));
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenFail()
    {
        Given
            .New<Result<Guid>>(out var resultVar, static () => _error)
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.Be(_value));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*{_value}*{_error.Message}*"));
    }

    [Fact]
    public void BeSuccess_ShouldReportActual_WhenFail()
    {
        Given
            .New<Result<Guid>>(out var resultVar, static () => _error)
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeSuccess());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*{_error.Message}*"));
    }

    [Fact]
    public void BeFailure_ShouldReportActual_WhenSuccess()
    {
        Given
            .New<Result<Guid>>(out var resultVar, static () => _value)
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeFailure());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Match($"*{_value}*"));
    }

    [Fact]
    public void BeNull_ShouldFail_WhenNotNull()
    {
        Given
            .New<Result<Guid>>(out var resultVar, static () => _value)
            .Sut(out var sutVar, resultVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeNull());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }
}

public sealed class ResultAssertionsTestsGivenContext(BaseTest test) : GivenContext<ResultAssertionsTestsGivenContext, ResultAssertions<Guid>, Result<Guid>>(test)
{
    protected override ResultAssertions<Guid> CreateSut(Result<Guid> arg) => arg.Should();
}
