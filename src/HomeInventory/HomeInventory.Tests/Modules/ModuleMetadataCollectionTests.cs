using HomeInventory.Modules;
using HomeInventory.Modules.Interfaces;

namespace HomeInventory.Tests.Modules;

[UnitTest]
public sealed class ModuleMetadataCollectionTests() : BaseTest<ModuleMetadataCollectionTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task CreateDependencyGraphAsync_ShouldSkipModule_WhenModuleIsDisabled()
    {
        Given
            .Module(out var disabledModule)
            .IndependentModule(out var enabledModule)
            .Sut(out var sutVar, disabledModule, enabledModule)
            .AllowAllExcept<SubjectModule>(out var allowedToLoadVar);

        var then = await When
            .InvokedAsync(sutVar, allowedToLoadVar, static (sut, allowedToLoad, ct) => sut.CreateDependencyGraphAsync(allowedToLoad, ct));

        then
            .Result(enabledModule, static (graph, expectedModule) =>
                graph.Nodes.Should().ContainSingle().Which
                    .Value.Module.Should().BeSameAs(expectedModule));
    }

    [Fact]
    public async Task CreateDependencyGraphAsync_ShouldSkipDependentModule_WhenDependencyIsDisabled()
    {
        Given
            .Module(out var disabledModule)
            .DependentModule(out var dependentModule)
            .Sut(out var sutVar, disabledModule, dependentModule)
            .AllowAllExcept<SubjectModule>(out var allowedToLoadVar);

        var then = await When
            .InvokedAsync(sutVar, allowedToLoadVar, static (sut, allowedToLoad, ct) => sut.CreateDependencyGraphAsync(allowedToLoad, ct));

        then
            .Result(static graph => graph.Nodes.Should().BeEmpty());
    }

    [Fact]
    public async Task CreateDependencyGraphAsync_ShouldPlaceDependency_BeforeDependentModule()
    {
        Given
            .Module(out var dependency)
            .DependentModule(out var dependentModule)
            .Sut(out var sutVar, dependentModule, dependency)
            .AllowAll(out var allowedToLoadVar);

        var then = await When
            .InvokedAsync(sutVar, allowedToLoadVar, static (sut, allowedToLoad, ct) => sut.CreateDependencyGraphAsync(allowedToLoad, ct));

        then
            .Result(dependency, dependentModule, static (graph, expectedFirst, expectedSecond) =>
                graph.KahnTopologicalSort().Select(static n => n.Value.Module).Should().Equal(expectedFirst, expectedSecond));
    }
}

public sealed class ModuleMetadataCollectionTestsGivenContext(BaseTest test) : GivenContext<ModuleMetadataCollectionTestsGivenContext>(test)
{
    public ModuleMetadataCollectionTestsGivenContext Module(out IVariable<IModule> baseModule) =>
        New(out baseModule, static () => new SubjectModule());

    public ModuleMetadataCollectionTestsGivenContext IndependentModule(out IVariable<IModule> independentModule) =>
        New(out independentModule, static () => new SubjectDependentModule());

    public ModuleMetadataCollectionTestsGivenContext DependentModule(out IVariable<IModule> dependentModule) =>
        New(out dependentModule, static () =>
        {
            var module = new SubjectDependentModule();
            module.DependsOn<SubjectModule>();
            return module;
        });

    public ModuleMetadataCollectionTestsGivenContext AllowAllExcept<TModule>(out IVariable<Func<ModuleMetadata, CancellationToken, Task<bool>>> allowedToLoad)
        where TModule : IModule =>
        New(out allowedToLoad, static () => static (metadata, _) => Task.FromResult(metadata.ModuleType != typeof(TModule)));

    public ModuleMetadataCollectionTestsGivenContext AllowAll(out IVariable<Func<ModuleMetadata, CancellationToken, Task<bool>>> allowedToLoad) =>
        New(out allowedToLoad, static () => static (_, _) => Task.FromResult(true));

    internal ModuleMetadataCollectionTestsGivenContext Sut(
        out IVariable<ModuleMetadataCollection> sut,
        IVariable<IModule> module1Var,
        IVariable<IModule> module2Var) =>
        New(out sut, module1Var, module2Var, static (m1, m2) => new([m1, m2]));
}
