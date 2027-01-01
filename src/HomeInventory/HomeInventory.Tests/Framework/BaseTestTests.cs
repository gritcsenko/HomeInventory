namespace HomeInventory.Tests.Framework;

[UnitTest]
public sealed class BaseTestTests : BaseTest
{
    [Fact]
    public void Cancellation_ShouldBeCancelled_WhenTestIsCancelled()
    {
        var token = Cancellation.Token;

        TestContext.Current.CancelCurrentTest();

        token.IsCancellationRequested.Should().BeTrue();
    }
}
