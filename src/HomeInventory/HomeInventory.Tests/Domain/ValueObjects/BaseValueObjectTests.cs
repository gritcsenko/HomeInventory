using HomeInventory.Domain.Primitives;

namespace HomeInventory.Tests.Domain.ValueObjects;

public abstract class BaseValueObjectTests<TGivenContext, TValueObject>(Func<BaseTest<TGivenContext>, TGivenContext> createGiven) : BaseTest<TGivenContext>(createGiven)
    where TGivenContext : GivenContext<TGivenContext>
    where TValueObject : ValueObject<TValueObject>
{
    [Fact]
    public void Equals_Should_ReturnTrue_When_ArgumentsAreSame()
    {
        GivenSame(out var sutVar, out var otherVar);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public void OpEquality_Should_ReturnTrue_When_ArgumentsAreSame()
    {
        GivenSame(out var sutVar, out var otherVar);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut == other);

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public void OpInequality_Should_ReturnFalse_When_ArgumentsAreSame()
    {
        GivenSame(out var sutVar, out var otherVar);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut != other);

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public void GetHashCode_Should_ReturnSameHash_When_ArgumentsAreSame()
    {
        GivenSame(out var sutVar, out var otherVar);

        var then = When
            .Invoked(sutVar, static sut => sut.GetHashCode());

        then
            .Result(otherVar, static (actual, other) => actual.Should().Be(other.GetHashCode()));
    }

    protected abstract void GivenSame(out IVariable<TValueObject> sut, out IVariable<TValueObject> other);
}

public abstract class BaseValueObjectTests<TGivenContext, TValueObject, TArg>(Func<BaseTest<TGivenContext>, TGivenContext> createGiven) : BaseValueObjectTests<TGivenContext, TValueObject>(createGiven)
    where TGivenContext : GivenContext<TGivenContext, TValueObject, TArg>
    where TValueObject : ValueObject<TValueObject>
{
    [Fact]
    public void Equals_Should_ReturnFalse_When_ArgumentDiffers()
    {
        GivenPair(out var sutVar, out var otherVar, 1);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    protected sealed override void GivenSame(out IVariable<TValueObject> sut, out IVariable<TValueObject> other) =>
        GivenPair(out sut, out other, 0);

    private void GivenPair(out IVariable<TValueObject> sut, out IVariable<TValueObject> other, int otherIndex) =>
        Given
            .New<TArg>(out var argVar, 2)
            .Sut(out sut, argVar[0])
            .Sut(out other, argVar[otherIndex]);
}

public abstract class BaseValueObjectTests<TGivenContext, TValueObject, TArg1, TArg2>(Func<BaseTest<TGivenContext>, TGivenContext> createGiven) : BaseValueObjectTests<TGivenContext, TValueObject>(createGiven)
    where TGivenContext : GivenContext<TGivenContext, TValueObject, TArg1, TArg2>
    where TValueObject : ValueObject<TValueObject>
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    public void Equals_Should_ReturnFalse_When_OneArgumentDiffers(int otherIndex1, int otherIndex2)
    {
        GivenPair(out var sutVar, out var otherVar, otherIndex1, otherIndex2);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    protected sealed override void GivenSame(out IVariable<TValueObject> sut, out IVariable<TValueObject> other) =>
        GivenPair(out sut, out other, 0, 0);

    private void GivenPair(out IVariable<TValueObject> sut, out IVariable<TValueObject> other, int otherIndex1, int otherIndex2) =>
        Given
            .New<TArg1>(out var arg1Var, 2)
            .New<TArg2>(out var arg2Var, 2)
            .Sut(out sut, arg1Var[0], arg2Var[0])
            .Sut(out other, arg1Var[otherIndex1], arg2Var[otherIndex2]);
}
