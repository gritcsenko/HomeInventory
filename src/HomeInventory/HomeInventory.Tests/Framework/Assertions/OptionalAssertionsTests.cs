using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public sealed class OptionalAssertionsTests() : BaseTest<OptionalAssertionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void BeSome_ShouldPassValueToAction_WhenHasValue()
    {
        Given
            .New<Guid>(out var valueVar)
            .New<List<Guid>>(out var capturedVar, static () => [])
            .New<Optional<Guid>, Guid>(out var optionalVar, valueVar, static value => value)
            .Sut(out var sutVar, optionalVar);

        var then = When
            .Invoked(sutVar, capturedVar, static (sut, captured) => sut.BeSome(captured.Add));

        then
            .Result(capturedVar, valueVar, static (_, captured, value) => captured.Should().ContainSingle().Which.Should().Be(value));
    }

    [Fact]
    public void BeSome_ShouldFail_WhenNone()
    {
        Given
            .New<Optional<Guid>>(out var optionalVar, static () => None.Default)
            .Sut(out var sutVar, optionalVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeSome(static _ => throw new InvalidOperationException("The action must not be invoked")));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }
}

public sealed class OptionalAssertionsTestsGivenContext(BaseTest test) : GivenContext<OptionalAssertionsTestsGivenContext, OptionalAssertions<Guid>, Optional<Guid>>(test)
{
    protected override OptionalAssertions<Guid> CreateSut(Optional<Guid> arg) => arg.Should();
}
