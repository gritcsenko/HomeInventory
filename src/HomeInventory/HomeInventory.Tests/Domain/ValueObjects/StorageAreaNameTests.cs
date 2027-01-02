using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

[UnitTest]
public sealed class StorageAreaNameTests() : BaseValueObjectTests<StorageAreaNameTestsGivenContext, StorageAreaName, string>(static t => new(t))
{
    [Fact]
    public void Value_Should_ReturnValue()
    {
        Given
            .New<string>(out var valueVar)
            .Sut(out var sutVar, valueVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Value);

        then
            .Result(valueVar, static (actual, value) => actual.Should().Be(value));
    }
}

public sealed class StorageAreaNameTestsGivenContext(BaseTest test) : GivenContext<StorageAreaNameTestsGivenContext, StorageAreaName, string>(test)
{
    protected override StorageAreaName CreateSut(string arg) => new(arg);
}
