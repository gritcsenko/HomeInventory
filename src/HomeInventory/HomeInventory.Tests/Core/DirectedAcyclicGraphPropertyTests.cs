using FsCheck;
using FsCheck.Xunit;

namespace HomeInventory.Tests.Core;

[UnitTest]
public class DirectedAcyclicGraphPropertyTests : BaseTest
{
    [Property]
    public void KahnTopologicalSort_Should_ReturnEveryNodeAfterItsSources(NonNull<(byte First, byte Second)[]> pairs)
    {
        var sut = CreateSut(pairs.Get);

        var sorted = sut.KahnTopologicalSort().ToArray();

        using var scope = new AssertionScope();
        sorted.Should().BeEquivalentTo(sut.Nodes, static options => options.ComparingByValue<DirectedAcyclicGraph<byte, int>.Node>());
        sorted.SelectMany(static node => node.Incoming)
            .Should().OnlyContain(edge => Array.IndexOf(sorted, edge.Source) < Array.IndexOf(sorted, edge.Destination));
    }

    private static DirectedAcyclicGraph<byte, int> CreateSut(IEnumerable<(byte First, byte Second)> pairs)
    {
        var graph = new DirectedAcyclicGraph<byte, int>();
        foreach (var (index, (first, second)) in pairs.Index())
        {
            var from = GetNode(Math.Min(first, second));
            var to = GetNode(Math.Max(first, second));
            if (from != to)
            {
                graph.AddEdge(from, to, index);
            }
        }

        return graph;

        DirectedAcyclicGraph<byte, int>.Node GetNode(byte value) => graph.GetOrAddNode(value, static (node, value) => node.Value == value);
    }
}
