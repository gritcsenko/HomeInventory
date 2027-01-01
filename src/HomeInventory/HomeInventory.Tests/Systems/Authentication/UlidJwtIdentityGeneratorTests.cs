using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Web.UserManagement.Authentication;

namespace HomeInventory.Tests.Systems.Authentication;

[UnitTest]
public class UlidJwtIdentityGeneratorTests : BaseTest
{
    private readonly IIdSupplier<Ulid> _supplier = Substitute.For<IIdSupplier<Ulid>>();

    [Fact]
    public void GenerateNew_Should_ReturnSuppliedId()
    {
        var expected = Ulid.NewUlid();
        _supplier.Supply().Returns(expected);
        var sut = CreateSut();

        var actual = sut.GenerateNew();

        actual.Should().Be(expected.ToString());
    }

    [Fact]
    public void GenerateNew_Should_ReturnNewValue_WhenCalledSecondTime()
    {
        _supplier.Supply().Returns(Ulid.NewUlid(), Ulid.NewUlid());
        var sut = CreateSut();
        var first = sut.GenerateNew();

        var actual = sut.GenerateNew();

        actual.Should().NotBe(first);
    }

    private UlidJwtIdentityGenerator CreateSut() => new(_supplier);
}
