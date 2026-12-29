using LanguageExt.Traits;

namespace HomeInventory.Tests.Framework.Assertions;

public class ResultAssertions<T, TError>(Result<T, TError> instance, AssertionChain assertionChain) : ReferenceTypeAssertions<Result<T, TError>, ResultAssertions<T, TError>>(instance, assertionChain)
    where TError : Error
{
    protected override string Identifier => "validation";

    public AndWhichConstraint<ResultAssertions<T, TError>, TError> BeFail(string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .BecauseOf(because, becauseArgs)
            .WithExpectation("Expected {context:validation} to be Fail{reason}, ", c => c
                .Given(() => Subject)
                .ForCondition(subject => subject.IsFail)
                .FailWith("but found to be {0}.", Subject));

        var failValue = Subject.Match(_ => default!, x => x);
        return new(this, failValue);
    }

    public AndWhichConstraint<ResultAssertions<T, TError>, T> BeSuccess(string because = "", params object[] becauseArgs)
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

    public AndConstraint<ResultAssertions<T, TError>> BeSuccess(Action<T> action, string because = "", params object[] becauseArgs)
    {
        BeSuccess(because, becauseArgs);
        Subject.IfSuccess(action);

        return new(this);
    }

    public AndConstraint<ResultAssertions<T, TError>> Be(T expected, string because = "", params object[] becauseArgs)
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
