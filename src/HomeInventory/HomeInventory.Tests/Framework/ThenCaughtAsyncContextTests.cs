using Xunit.Sdk;

namespace HomeInventory.Tests.Framework;

[UnitTest]
public sealed class ThenCaughtAsyncContextTests() : BaseTest<ThenCaughtAsyncContextTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task ExceptionAsync_ShouldPassException_WhenTaskFails()
    {
        Given
            .New<InvalidOperationException>(out var expectedVar, static () => new())
            .New<List<Exception>>(out var caughtVar, static () => [])
            .Sut(out var sutVar, expectedVar, static (expected, _) => Task.FromException(expected));

        var then = await When
            .InvokedAsync(sutVar, caughtVar, static (sut, caught, _) => sut.ExceptionAsync<InvalidOperationException>(ex => caught.Add(ex.Which)));

        then
            .EnsureThat(caughtVar, expectedVar, static (caught, expected) => caught.Should().ContainSingle().Which.Should().BeSameAs(expected));
    }

    [Fact]
    public async Task ExceptionAsync_ShouldPassException_WhenThrownBeforeTaskExists()
    {
        Given
            .New<InvalidOperationException>(out var expectedVar, static () => new())
            .New<List<Exception>>(out var caughtVar, static () => [])
            .Sut(out var sutVar, expectedVar, static (expected, _) => throw expected);

        var then = await When
            .InvokedAsync(sutVar, caughtVar, static (sut, caught, _) => sut.ExceptionAsync<InvalidOperationException>(ex => caught.Add(ex.Which)));

        then
            .EnsureThat(caughtVar, expectedVar, static (caught, expected) => caught.Should().ContainSingle().Which.Should().BeSameAs(expected));
    }

    [Fact]
    public async Task ExceptionAsync_ShouldPassTestToken()
    {
        Given
            .New<List<CancellationToken>>(out var tokensVar, static () => [])
            .Sut(out var sutVar, tokensVar, static (tokens, t) =>
            {
                tokens.Add(t);
                return Task.FromException(new InvalidOperationException());
            });

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, _) => sut.ExceptionAsync<InvalidOperationException>(static _ => { }));

        then
            .EnsureThat(tokensVar, tokens => tokens.Should().ContainSingle().Which.Should().Be(Cancellation.Token));
    }

    [Fact]
    public async Task ExceptionAsync_ShouldFail_WhenNothingIsThrown()
    {
        Given
            .New<object>(out var subjectVar)
            .Sut(out var sutVar, subjectVar, static (_, _) => Task.CompletedTask);

        var then = await When
            .InvokedAsync(sutVar[0], static async (sut, _) => (await Record.ExceptionAsync(() => sut.ExceptionAsync<InvalidOperationException>(static _ => { })))!);

        then
            .Result(static actual => actual.Should().BeOfType<XunitException>().Which.Message.Should().Contain("no exception was thrown"));
    }

    [Fact]
    public async Task ExceptionAsync_ShouldFail_WhenExceptionIsOfDerivedType()
    {
        Given
            .New<object>(out var subjectVar)
            .Sut(out var sutVar, subjectVar, static (_, _) => Task.FromException(new ObjectDisposedException(null)));

        var then = await When
            .InvokedAsync(sutVar[0], static async (sut, _) => (await Record.ExceptionAsync(() => sut.ExceptionAsync<InvalidOperationException>(static _ => { })))!);

        then
            .Result(static actual => actual.Should().BeOfType<XunitException>().Which.Message.Should().Contain(nameof(ObjectDisposedException)));
    }
}

public sealed class ThenCaughtAsyncContextTestsGivenContext(BaseTest test) : GivenContext<ThenCaughtAsyncContextTestsGivenContext>(test)
{
    public ThenCaughtAsyncContextTestsGivenContext Sut<TSubject>(out IVariable<ThenCaughtAsyncContext> sut, IVariable<TSubject> subject, Func<TSubject, CancellationToken, Task> invoke)
        where TSubject : notnull =>
        New(out sut, subject, value => CreateSut(value, invoke));

    private ThenCaughtAsyncContext CreateSut<TSubject>(TSubject subject, Func<TSubject, CancellationToken, Task> invoke)
        where TSubject : notnull
    {
        var variables = new VariablesContainer();
        var variable = new Variable<TSubject>(nameof(subject));
        variables.Add(variable, () => subject);
        return new WhenContext(variables, Cancellation).Caught(variable, invoke);
    }
}
