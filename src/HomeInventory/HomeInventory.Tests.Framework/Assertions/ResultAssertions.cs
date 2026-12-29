namespace HomeInventory.Tests.Framework.Assertions;

public class ResultAssertions<T>(Result<T> instance, AssertionChain assertionChain) : ReferenceTypeAssertions<Result<T>, ResultAssertions<T>>(instance, assertionChain)
{
    protected override string Identifier => "validation";

    public AndWhichConstraint<ResultAssertions<T>, Error> BeFailure(string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .BecauseOf(because, becauseArgs)
            .WithExpectation("Expected {context:validation} to be Fail{reason}, ", c => c
                .Given(() => Subject)
                .ForCondition(subject => subject.IsFail)
                .FailWith("but found to be {0}.", Subject));

        var failValue = Subject.Match(_ => null!, x => x);
        return new(this, failValue);
    }

    public AndWhichConstraint<ResultAssertions<T>, T> BeSuccess(string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .BecauseOf(because, becauseArgs)
            .WithExpectation("Expected {context:validation} to be Success{reason}, ", c => c
                .Given(() => Subject)
                .ForCondition(subject => subject.IsSuccess)
                .FailWith("but found to be {0}.", Subject));

        var successValue = Subject.Match(x => x, _ => default!);
        return new(this, successValue);
    }

    public AndConstraint<ResultAssertions<T>> BeSuccess(Action<T> action, string because = "", params object[] becauseArgs)
    {
        BeSuccess(because, becauseArgs);
        Subject.IfSuccess(action);

        return new(this);
    }

    public AndConstraint<ResultAssertions<T>> Be(T expected, string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .BecauseOf(because, becauseArgs)
            .WithExpectation("Expected {context:validation} to be Success {0}{reason}, ", expected, c => c
                .Given(() => Subject)
                .ForCondition(subject => subject.IsSuccess)
                .ForCondition(subject => subject.Equals(expected))
                .FailWith("but found to be {0}", Subject));

        return new(this);
    }
}
