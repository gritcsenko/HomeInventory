using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class UlidAssertionsTests() : BaseTest<UlidAssertionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void BeEmpty_ShouldPass_WhenEmpty()
    {
        Given
            .Empty(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, static sut => sut.BeEmpty());

        then
            .Result(valueVar, static (actual, value) => actual.And.Subject.Should().Be(value));
    }

    [Fact]
    public void BeEmpty_ShouldFail_WhenNotEmpty()
    {
        Given
            .New<Ulid>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.BeEmpty());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Contain("to be empty"));
    }

    [Fact]
    public void NotBeEmpty_ShouldPass_WhenNotEmpty()
    {
        Given
            .New<Ulid>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, static sut => sut.NotBeEmpty());

        then
            .Result(valueVar, static (actual, value) => actual.And.Subject.Should().Be(value));
    }

    [Fact]
    public void NotBeEmpty_ShouldFail_WhenEmpty()
    {
        Given
            .Empty(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.NotBeEmpty());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Contain("to be empty"));
    }

    [Fact]
    public void Be_ShouldPass_WhenSame()
    {
        Given
            .New<Ulid>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, valueVar, static (sut, value) => sut.Be(value.ToString()));

        then
            .Result(valueVar, static (actual, value) => actual.And.Subject.Should().Be(value));
    }

    [Fact]
    public void Be_ShouldFail_WhenDifferent()
    {
        Given
            .New<Ulid>(out var valueVar)
            .New<Ulid>(out var otherVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, otherVar, static (sut, other) => sut.Be(other.ToString()));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void Be_ShouldThrow_WhenNotUlid()
    {
        Given
            .New<Ulid>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.Be("text"));

        then
            .Exception<ArgumentException>(static ex => ex.Which.Message.Should().Contain("\"text\""));
    }

    [Fact]
    public void NotBe_ShouldPass_WhenDifferent()
    {
        Given
            .New<Ulid>(out var valueVar)
            .New<Ulid>(out var otherVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.NotBe(other.ToString()));

        then
            .Result(valueVar, static (actual, value) => actual.And.Subject.Should().Be(value));
    }

    [Fact]
    public void NotBe_ShouldFail_WhenSame()
    {
        Given
            .New<Ulid>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, valueVar, static (sut, value) => sut.NotBe(value.ToString()));

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().NotBeEmpty());
    }

    [Fact]
    public void NotBe_ShouldThrow_WhenNotUlid()
    {
        Given
            .New<Ulid>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Caught(sutVar, static sut => sut.NotBe("text"));

        then
            .Exception<ArgumentException>(static ex => ex.Which.Message.Should().Contain("\"text\""));
    }
}

public sealed class UlidAssertionsTestsGivenContext : GivenContext<UlidAssertionsTestsGivenContext, UlidAssertions, Ulid>
{
    public UlidAssertionsTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeUlid();

    internal UlidAssertionsTestsGivenContext Empty(out IVariable<Ulid> empty) =>
        New(out empty, static () => Ulid.Empty);

    protected override UlidAssertions CreateSut(Ulid arg) => arg.Should();
}
