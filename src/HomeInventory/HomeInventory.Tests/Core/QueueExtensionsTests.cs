using System.Collections.Concurrent;

namespace HomeInventory.Tests.Core;

[UnitTest]
public class QueueExtensionsTests : BaseTest
{
    [Fact]
    public void DequeueOrNone_ShouldRemoveFirstItem_WhenNotEmpty()
    {
        var expected = Fixture.Create<object>();
        var other = Fixture.Create<object>();
        var sut = new ConcurrentQueue<object>([expected, other]);

        var actual = sut.DequeueOrNone();

        using var scope = new AssertionScope();
        actual.OrDefault().Should().BeSameAs(expected);
        sut.Should().ContainSingle().Which.Should().BeSameAs(other);
    }

    [Fact]
    public void DequeueOrNone_ShouldReturnNone_WhenEmpty()
    {
        var sut = new ConcurrentQueue<object>();

        var actual = sut.DequeueOrNone();

        actual.IsNone.Should().BeTrue();
    }
}
