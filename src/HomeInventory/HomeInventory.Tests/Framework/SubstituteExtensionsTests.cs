using Xunit.Sdk;

namespace HomeInventory.Tests.Framework;

[UnitTest]
public sealed class SubstituteExtensionsTests() : BaseTest<SubstituteExtensionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void ReceivedNoCalls_ShouldPass_WhenNothingWasCalled()
    {
        Given
            .SubstituteFor<IDisposable>(out var sutVar);

        var then = When
            .Invoked(sutVar, static sut => sut.ReceivedNoCalls());

        then
            .EnsureThat(sutVar, static sut => sut.ReceivedCalls().Should().BeEmpty());
    }

    [Fact]
    public void ReceivedNoCalls_ShouldFail_WhenMethodWasCalled()
    {
        Given
            .SubstituteFor(out IVariable<IDisposable> sutVar, static substitute => substitute.Dispose());

        var then = When
            .Caught(sutVar, static sut => sut.ReceivedNoCalls());

        then
            .Exception<XunitException>(static exception => exception.Which.Message.Should().Contain("ReceivedCalls() to be empty"));
    }
}

public sealed class SubstituteExtensionsTestsGivenContext(BaseTest test) : GivenContext<SubstituteExtensionsTestsGivenContext>(test);
