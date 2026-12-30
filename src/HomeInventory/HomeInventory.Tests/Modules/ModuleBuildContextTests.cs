using HomeInventory.Modules.Interfaces;

namespace HomeInventory.Tests.Modules;

[UnitTest]
public class ModuleBuildContextTests() : BaseTest<ModuleBuildContextTestsGivenContext>(t => new(t))
{
    [Fact]
    public void ApplicationBuilder_Should_ReturnApp()
    {
        Given
            .New<SubjectApp>(out var appVar, () => new())
            .Sut(out var sutVar, appVar);

        var then = When.Invoked(sutVar, sut => sut.ApplicationBuilder);

        then.Result(appVar, (actual, expected) => actual.Should().BeSameAs(expected));
    }

    [Fact]
    public void EndpointRouteBuilder_Should_ReturnApp()
    {
        Given
            .New<SubjectApp>(out var appVar, () => new())
            .Sut(out var sutVar, appVar);

        var then = When.Invoked(sutVar, sut => sut.EndpointRouteBuilder);

        then.Result(appVar, (actual, expected) => actual.Should().BeSameAs(expected));
    }

    [Fact]
    public void BuildAppAsync_Should_NotStartNextModule_UntilPreviousFinishes()
    {
        Given
            .New<SubjectApp>(out var appVar, () => new())
            .SubstituteFor<IModule>(out var unfinishedVar, static m => m.BuildAppAsync(Arg.Any<IModuleBuildContext>(), Arg.Any<CancellationToken>()).Returns(new TaskCompletionSource().Task))
            .SubstituteFor<IModule>(out var nextVar)
            .Sut(out var sutVar, appVar);

        var then = When
            .Invoked(sutVar, unfinishedVar, nextVar, static (sut, unfinished, next) => sut.BuildAppAsync([unfinished, next]));

        then
            .Ensure(nextVar, static next => next.DidNotReceiveWithAnyArgs().BuildAppAsync(null!));
    }
}
