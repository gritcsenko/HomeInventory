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
        Given
            .New<TArg>(out var argVar, 2)
            .Sut(out var sutVar, argVar[0])
            .Sut(out var otherVar, argVar[1]);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    protected sealed override void GivenSame(out IVariable<TValueObject> sut, out IVariable<TValueObject> other) =>
        Given
            .New<TArg>(out var argVar)
            .Sut(out sut, argVar)
            .Sut(out other, argVar);
}

public abstract class BaseValueObjectTests<TGivenContext, TValueObject, TArg1, TArg2>(Func<BaseTest<TGivenContext>, TGivenContext> createGiven) : BaseValueObjectTests<TGivenContext, TValueObject>(createGiven)
    where TGivenContext : GivenContext<TGivenContext, TValueObject, TArg1, TArg2>
    where TValueObject : ValueObject<TValueObject>
{
    [Fact]
    public void Equals_Should_ReturnFalse_When_OnlyFirstArgumentDiffers()
    {
        Given
            .New<TArg1>(out var arg1Var, 2)
            .New<TArg2>(out var arg2Var)
            .Sut(out var sutVar, arg1Var[0], arg2Var[0])
            .Sut(out var otherVar, arg1Var[1], arg2Var[0]);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    [Fact]
    public void Equals_Should_ReturnFalse_When_OnlySecondArgumentDiffers()
    {
        Given
            .New<TArg1>(out var arg1Var)
            .New<TArg2>(out var arg2Var, 2)
            .Sut(out var sutVar, arg1Var[0], arg2Var[0])
            .Sut(out var otherVar, arg1Var[0], arg2Var[1]);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

    protected sealed override void GivenSame(out IVariable<TValueObject> sut, out IVariable<TValueObject> other) =>
        Given
            .New<TArg1>(out var arg1Var)
            .New<TArg2>(out var arg2Var)
            .Sut(out sut, arg1Var, arg2Var)
            .Sut(out other, arg1Var, arg2Var);
}
