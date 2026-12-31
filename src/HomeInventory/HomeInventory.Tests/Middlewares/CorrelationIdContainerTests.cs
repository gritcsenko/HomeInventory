using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Web.ErrorHandling;

namespace HomeInventory.Tests.Middlewares;

[UnitTest]
public class CorrelationIdContainerTests : BaseTest
{
    private readonly IIdSupplier<Ulid> _supplier = Substitute.For<IIdSupplier<Ulid>>();

    [Fact]
    public void CorrelationId_Should_BeSuppliedId_When_Created()
    {
        var expected = Ulid.NewUlid();
        _supplier.Supply().Returns(expected);

        var sut = CreateSut();

        sut.CorrelationId.Should().Be(expected.ToString());
    }

    [Fact]
    public void GenerateNew_Should_UpdateCorrelationId()
    {
        var expected = Ulid.NewUlid();
        _supplier.Supply().Returns(Ulid.NewUlid(), expected);
        var sut = CreateSut();

        sut.GenerateNew();

        sut.CorrelationId.Should().Be(expected.ToString());
    }

    [Fact]
    public void SetExisting_Should_UpdateCorrelationId()
    {
        var sut = CreateSut();
        var expected = Fixture.Create<string>();

        sut.SetExisting(expected);

        var actual = sut.CorrelationId;
        actual.Should().Be(expected);
    }

    private CorrelationIdContainer CreateSut() => new(_supplier);
}
