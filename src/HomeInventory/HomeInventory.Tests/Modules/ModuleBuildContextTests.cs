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
            .EnsureThat(nextVar, static next => next.DidNotReceiveWithAnyArgs().BuildAppAsync(null!));
    }

    [Fact]
    public async Task BuildAppAsync_Should_StartNextModule_WhenPreviousFinishes()
    {
        Given
            .New<SubjectApp>(out var appVar, () => new())
            .New<TaskCompletionSource>(out var previousVar, () => new())
            .SubstituteFor<IModule, TaskCompletionSource>(out var unfinishedVar, previousVar, static (m, previous) => m.BuildAppAsync(Arg.Any<IModuleBuildContext>(), Arg.Any<CancellationToken>()).Returns(previous.Task))
            .SubstituteFor<IModule>(out var nextVar)
            .Sut(out var sutVar, appVar)
            .New(out var buildingVar, sutVar, unfinishedVar, nextVar, static (sut, unfinished, next) => sut.BuildAppAsync([unfinished, next]));

        var then = await When
            .InvokedAsync(previousVar, buildingVar, static (previous, building, _) =>
            {
                previous.SetResult();
                return building;
            });

        then
            .EnsureThat(nextVar, static next => next.ReceivedWithAnyArgs(1).BuildAppAsync(null!));
    }
}
