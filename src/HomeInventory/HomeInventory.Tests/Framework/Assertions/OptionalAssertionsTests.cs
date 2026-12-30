using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public sealed class OptionalAssertionsTests
{
    private static readonly Guid _value = Guid.NewGuid();
    private readonly Optional<Guid> _some = _value;
    private readonly Optional<Guid> _none = None.Default;

    [Fact]
    public void BeSome_ShouldPassValueToAction_WhenHasValue()
    {
        Guid? captured = null;
        var sut = _some.Should();

        sut.BeSome(x => captured = x);

        captured.Should().Be(_value);
    }

    [Fact]
    public void BeSome_ShouldFail_WhenNone()
    {
        var invoked = false;
        var sut = _none.Should();

        Action action = () => sut.BeSome(_ => invoked = true);

        action.Should().Throw<XunitException>();
        invoked.Should().BeFalse();
    }
}
