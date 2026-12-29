using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public sealed class ResultAssertionsTests
{
    private static readonly Guid _value = Guid.NewGuid();
    private static readonly Guid _other = Guid.NewGuid();
    private static readonly Error _error = new TestDummyError(Guid.NewGuid().ToString());
    private readonly Result<Guid, Error> _success = _value;
    private readonly Result<Guid, Error> _fail = _error;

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

        Action action = () => sut.Be(_other);

        action.Should().Throw<XunitException>().WithMessage($"*{_other}*{_value}*");
    }

    [Fact]
    public void Be_ShouldReportExpectedAndActual_WhenFail()
    {
        var sut = _fail.Should();

        Action action = () => sut.Be(_value);

        action.Should().Throw<XunitException>().WithMessage($"*{_value}*{_error.Message}*");
    }

    [Fact]
    public void BeSuccess_ShouldReportActual_WhenFail()
    {
        var sut = _fail.Should();

        Action action = () => sut.BeSuccess();

        action.Should().Throw<XunitException>().WithMessage($"*{_error.Message}*");
    }

    [Fact]
    public void BeFailure_ShouldReportActual_WhenSuccess()
    {
        var sut = _success.Should();

        Action action = () => sut.BeFailure();

        action.Should().Throw<XunitException>().WithMessage($"*{_value}*");
    }

    [Fact]
    public void BeNull_ShouldFail_WhenNotNull()
    {
        var sut = _success.Should();

        Action action = () => sut.BeNull();

        action.Should().Throw<XunitException>();
    }
}
