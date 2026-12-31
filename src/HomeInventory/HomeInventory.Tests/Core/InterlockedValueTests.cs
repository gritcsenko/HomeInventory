namespace HomeInventory.Tests.Core;

[UnitTest]
public class InterlockedValueTests : BaseTest
{
    [Fact]
    public void HasValue_ShouldBeFalse_AfterCreation()
    {
        var sut = new InterlockedValue<object>();

        sut.HasValue.Should().BeFalse();
    }

    [Fact]
    public void HasValue_ShouldBeTrue_WhenCreatedWithValue()
    {
        var sut = new InterlockedValue<object>(Fixture.Create<object>());

        sut.HasValue.Should().BeTrue();
    }

    [Fact]
    public void TrySet_ShouldStoreValue_WhenEmpty()
    {
        var expected = Fixture.Create<object>();
        var sut = new InterlockedValue<object>();

        var actual = sut.TrySet(expected);

        using var scope = new AssertionScope();
        actual.Should().BeTrue();
        sut.TakeOrNone().OrDefault().Should().BeSameAs(expected);
    }

    [Fact]
    public void TrySet_ShouldKeepFirstValue_WhenNotEmpty()
    {
        var expected = Fixture.Create<object>();
        var sut = new InterlockedValue<object>(expected);

        var actual = sut.TrySet(Fixture.Create<object>());

        using var scope = new AssertionScope();
        actual.Should().BeFalse();
        sut.TakeOrNone().OrDefault().Should().BeSameAs(expected);
    }

    [Fact]
    public void TakeOrNone_ShouldRemoveValue_WhenNotEmpty()
    {
        var expected = Fixture.Create<object>();
        var sut = new InterlockedValue<object>(expected);

        var actual = sut.TakeOrNone();

        using var scope = new AssertionScope();
        actual.OrDefault().Should().BeSameAs(expected);
        sut.HasValue.Should().BeFalse();
    }

    [Fact]
    public void TakeOrNone_ShouldReturnNone_WhenEmpty()
    {
        var sut = new InterlockedValue<object>();

        var actual = sut.TakeOrNone();

        actual.IsNone.Should().BeTrue();
    }
}
