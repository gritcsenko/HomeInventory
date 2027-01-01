using HomeInventory.Domain.Primitives.Pools;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class FunctionPooledObjectPolicyTests : BaseTest
{
    [Fact]
    public void Create_ShouldReturnObjectOfFunction()
    {
        var expected = Fixture.Create<object>();
        var sut = new FunctionPooledObjectPolicy<object>(() => expected, Functional.None);

        var actual = sut.Create();

        actual.Should().BeSameAs(expected);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Return_ShouldReturnResultOfReset(bool expected)
    {
        var sut = new FunctionPooledObjectPolicy<object>(Fixture.Create<object>, _ => expected);

        var actual = sut.Return(Fixture.Create<object>());

        actual.Should().Be(expected);
    }

    [Fact]
    public void Return_ShouldResetAndAcceptObject_WhenResetIsAction()
    {
        var expected = Fixture.Create<object>();
        object? captured = null;
        var sut = new FunctionPooledObjectPolicy<object>(Fixture.Create<object>, Reset);

        var actual = sut.Return(expected);

        using var scope = new AssertionScope();
        actual.Should().BeTrue();
        captured.Should().BeSameAs(expected);

        void Reset(object x) => captured = x;
    }
}
