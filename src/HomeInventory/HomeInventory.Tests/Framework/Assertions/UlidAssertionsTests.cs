using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class UlidAssertionsTests : BaseTest
{
    private readonly Ulid _value = Ulid.NewUlid();
    private readonly Ulid _other = Ulid.NewUlid();

    [Fact]
    public void BeEmpty_ShouldPass_WhenEmpty() => ShouldPass(static () => Ulid.Empty.Should().BeEmpty());

    [Fact]
    public void BeEmpty_ShouldFail_WhenNotEmpty() => ShouldFail(() => _value.Should().BeEmpty());

    [Fact]
    public void NotBeEmpty_ShouldPass_WhenNotEmpty() => ShouldPass(() => _value.Should().NotBeEmpty());

    [Fact]
    public void NotBeEmpty_ShouldFail_WhenEmpty() => ShouldFail(static () => Ulid.Empty.Should().NotBeEmpty());

    [Fact]
    public void Be_ShouldPass_WhenSame() => ShouldPass(() => _value.Should().Be(_value.ToString()));

    [Fact]
    public void Be_ShouldFail_WhenDifferent() => ShouldFail(() => _value.Should().Be(_other.ToString()));

    [Fact]
    public void Be_ShouldThrow_WhenNotUlid() => ShouldRejectText(() => _value.Should().Be("text"));

    [Fact]
    public void NotBe_ShouldPass_WhenDifferent() => ShouldPass(() => _value.Should().NotBe(_other.ToString()));

    [Fact]
    public void NotBe_ShouldFail_WhenSame() => ShouldFail(() => _value.Should().NotBe(_value.ToString()));

    [Fact]
    public void NotBe_ShouldThrow_WhenNotUlid() => ShouldRejectText(() => _value.Should().NotBe("text"));

    private static void ShouldPass(Action action) => action.Should().NotThrow();

    private static void ShouldFail(Action action) => action.Should().Throw<XunitException>();

    private static void ShouldRejectText(Action action) => action.Should().Throw<ArgumentException>().WithMessage("*\"text\"*");
}
