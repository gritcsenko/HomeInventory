using ArchUnitNET.Domain;

namespace HomeInventory.Tests.Architecture;

public static class LayerDependencies
{
    private static readonly DirectedAcyclicGraph<IObjectProvider<IType>, None> _dependencies = CreateDependencies();

    private static DirectedAcyclicGraph<IObjectProvider<IType>, None> CreateDependencies()
    {
        var graph = new DirectedAcyclicGraph<IObjectProvider<IType>, None>();
        var core = graph.AddNode(ApplicationLayers.Core);
        var modules = graph.AddNode(ApplicationLayers.ModulesSdk);
        var domain = graph.AddNode(ApplicationLayers.Domain);
        var application = graph.AddNode(ApplicationLayers.Application);
        var infrastructure = graph.AddNode(ApplicationLayers.Infrastructure);
        var web = graph.AddNode(ApplicationLayers.Web);

        graph.AddEdge(modules, core, None.Default);
        graph.AddEdge(domain, core, None.Default);
        graph.AddEdge(domain, modules, None.Default);
        graph.AddEdge(application, core, None.Default);
        graph.AddEdge(application, domain, None.Default);
        graph.AddEdge(application, modules, None.Default);
        graph.AddEdge(infrastructure, core, None.Default);
        graph.AddEdge(infrastructure, modules, None.Default);
        graph.AddEdge(infrastructure, domain, None.Default);
        graph.AddEdge(infrastructure, application, None.Default);
        graph.AddEdge(web, core, None.Default);
        graph.AddEdge(web, modules, None.Default);
        graph.AddEdge(web, domain, None.Default);
        graph.AddEdge(web, application, None.Default);

        return graph;
    }

    public static IEnumerable<IObjectProvider<IType>> GetAllLayers() => _dependencies.Nodes.Select(node => node.Value);

    public static IEnumerable<IObjectProvider<IType>> NotDependsOn(IObjectProvider<IType> source)
    {
        var option = _dependencies.GetNodeOptional(source, static (n, v) => ReferenceEquals(n.Value, v));
        var otherLayers = GetAllLayers().Except([source]);
        return option.Match<IEnumerable<IObjectProvider<IType>>>(
            onSome: x => otherLayers.Except(x.Outgoing.Select(static e => e.Destination.Value)),
            onNone: () => otherLayers);
    }
}
