using HomeInventory.Logging;

namespace HomeInventory.Tests.Logging;

[UnitTest]
public sealed class ReadableStackTraceTests
{
    private const string _subject = "   at HomeInventory.Tests.Logging.StackTraceSubject.";

    [Fact]
    public void Format_Should_KeepOrdinaryMethod()
    {
        var exception = StackTraceSubject.Catch(StackTraceSubject.Ordinary);

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().Be(exception.StackTrace);
    }

    [Fact]
    public void Format_Should_ShowLambdaInItsMethod()
    {
        var exception = StackTraceSubject.Catch(StackTraceSubject.Lambda);

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "Lambda+(Int32 number, String text) => { } in ");
    }

    [Fact]
    public void Format_Should_ShowLambdaWithClosureInItsMethod()
    {
        var exception = StackTraceSubject.Catch(static () => StackTraceSubject.LambdaWithClosure("text"));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "LambdaWithClosure+() => { } in ");
    }

    [Fact]
    public void Format_Should_ShowLambdaThatUsesInstanceInItsMethod()
    {
        var exception = StackTraceSubject.Catch(new StackTraceSubject("text").LambdaWithInstance);

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "LambdaWithInstance+() => { } in ");
    }

    [Fact]
    public async Task Format_Should_ShowAsyncLambdaInItsMethod()
    {
        var exception = await StackTraceSubject.CatchAsync(StackTraceSubject.AsyncLambda);

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "AsyncLambda+(String text) => { } in ");
    }

    [Fact]
    public async Task Format_Should_ShowAsyncLambdaOfGenericMethodInItsMethod()
    {
        var exception = await StackTraceSubject.CatchAsync(StackTraceSubject.GenericAsyncLambda<string>);

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "GenericAsyncLambda+(T value) => { } in ");
    }

    [Fact]
    public void Format_Should_ShowLocalFunctionInItsMethod()
    {
        var exception = StackTraceSubject.Catch(StackTraceSubject.LocalFunction);

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "LocalFunction+Throw(Int32 number) in ");
    }

    [Fact]
    public void Format_Should_HideClosureParameterOfLocalFunction()
    {
        var exception = StackTraceSubject.Catch(static () => StackTraceSubject.LocalFunctionWithClosure("text"));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "LocalFunctionWithClosure+Throw() in ");
    }

    [Fact]
    public void Format_Should_HideClosureParametersAfterOtherParameters()
    {
        var exception = StackTraceSubject.Catch(static () => StackTraceSubject.LocalFunctionWithClosures("text"));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "LocalFunctionWithClosures+Throw[T](Int32 number) in ");
    }

    [Fact]
    public async Task Format_Should_ShowAsyncLocalFunctionWithClosureInItsMethod()
    {
        var exception = await StackTraceSubject.CatchAsync(static () => StackTraceSubject.AsyncLocalFunction("text"));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "AsyncLocalFunction+ThrowAsync(Int32 number) in ");
    }

    [Fact]
    public async Task Format_Should_ShowGenericAsyncLocalFunctionWithClosureInItsMethod()
    {
        var exception = await StackTraceSubject.CatchAsync(static () => StackTraceSubject.GenericAsyncLocalFunction("text"));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "GenericAsyncLocalFunction+ThrowAsync[T](T value) in ");
    }

    [Fact]
    public void Format_Should_ShowFileLocalTypeByItsName()
    {
        var exception = StackTraceSubject.Catch(StackTraceSubject.FileLocalType);

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith("   at HomeInventory.Tests.Logging.FileLocalSubject.Throw() in ");
    }

    [Fact]
    public void Format_Should_ShowLambdaInExplicitImplementationOfGenericInterface()
    {
        IStackTraceSubject<int> subject = new StackTraceSubject("text");
        var exception = StackTraceSubject.Catch(() => subject.Lambda(1));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "HomeInventory.Tests.Logging.IStackTraceSubject<System.Int32>.Lambda+() => { } in ");
    }

    [Fact]
    public void Format_Should_KeepAllCalls()
    {
        var exception = StackTraceSubject.Catch(StackTraceSubject.NestedLambda);

        var actual = ReadableStackTrace.Format(exception);

        actual.Split(Environment.NewLine).Select(static line => line.Split(" in ")[0]).Should().StartWith(
        [
            _subject + "NestedLambda+Throw()",
            _subject + "NestedLambda+() => { }",
            _subject + "NestedLambda()",
        ]);
    }

    [Fact]
    public void Format_Should_ShowIteratorLocalFunctionWithClosureInItsMethod()
    {
        var exception = StackTraceSubject.Catch(static () => StackTraceSubject.IteratorLocalFunction("text"));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "IteratorLocalFunction+Throw(Int32 number)+MoveNext() in ");
    }

    [Fact]
    public async Task Format_Should_ShowAsyncIteratorLocalFunctionWithClosureInItsMethod()
    {
        var exception = await StackTraceSubject.CatchAsync(static () => StackTraceSubject.AsyncIteratorLocalFunction("text"));

        var actual = ReadableStackTrace.Format(exception);

        actual.Should().StartWith(_subject + "AsyncIteratorLocalFunction+ThrowAsync(Int32 number)+MoveNext() in ");
    }
}
