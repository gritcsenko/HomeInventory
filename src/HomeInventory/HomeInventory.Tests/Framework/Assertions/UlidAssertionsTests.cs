using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class UlidAssertionsTests : BaseTest
{
    private readonly Ulid _value = Ulid.NewUlid();
    private readonly Ulid _other = Ulid.NewUlid();

    [Fact]
    public void BeEmpty_ShouldPass_WhenEmpty()
    {
        var sut = Ulid.Empty.Should();

        Action action = () => sut.BeEmpty();

        action.Should().NotThrow();
    }

    [Fact]
    public void BeEmpty_ShouldFail_WhenNotEmpty()
    {
        var sut = _value.Should();

        Action action = () => sut.BeEmpty();

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void NotBeEmpty_ShouldPass_WhenNotEmpty()
    {
        var sut = _value.Should();

        Action action = () => sut.NotBeEmpty();

        action.Should().NotThrow();
    }

    [Fact]
    public void NotBeEmpty_ShouldFail_WhenEmpty()
    {
        var sut = Ulid.Empty.Should();

        Action action = () => sut.NotBeEmpty();

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Be_ShouldPass_WhenSame()
    {
        var sut = _value.Should();

        Action action = () => sut.Be(_value.ToString());

        action.Should().NotThrow();
    }

    [Fact]
    public void Be_ShouldFail_WhenDifferent()
    {
        var sut = _value.Should();

        Action action = () => sut.Be(_other.ToString());

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void Be_ShouldThrow_WhenNotUlid()
    {
        var sut = _value.Should();

        Action action = () => sut.Be("text");

        action.Should().Throw<ArgumentException>().WithMessage("*\"text\"*");
    }

    [Fact]
    public void NotBe_ShouldPass_WhenDifferent()
    {
        var sut = _value.Should();

        Action action = () => sut.NotBe(_other.ToString());

        action.Should().NotThrow();
    }

    [Fact]
    public void NotBe_ShouldFail_WhenSame()
    {
        var sut = _value.Should();

        Action action = () => sut.NotBe(_value.ToString());

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void NotBe_ShouldThrow_WhenNotUlid()
    {
        var sut = _value.Should();

        Action action = () => sut.NotBe("text");

        action.Should().Throw<ArgumentException>().WithMessage("*\"text\"*");
    }
}
