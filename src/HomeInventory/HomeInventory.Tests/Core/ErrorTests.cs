namespace HomeInventory.Tests.Core;

[UnitTest]
public sealed class ErrorTests
{
    [Fact]
    public void ToException_ShouldReturnExceptionWithError()
    {
        var sut = TestDummyError.Fail;

        var actual = sut.ToException();

        using var scope = new AssertionScope();
        actual.Should().BeOfType<ErrorException>().Which.Error.Should().BeSameAs(sut);
        actual.Message.Should().Be(sut.Message);
    }
}
