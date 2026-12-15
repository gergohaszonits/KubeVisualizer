using System.Text.Json;
using KubeVisualizer.Api.Models;

namespace KubeVisualizer.Api.Graph;

public record EdgeKey(string Source, string Target, string Relation);

public record GraphDelta(
    IReadOnlyList<KubeNode> NodesUpserted,
    IReadOnlyList<string> NodesRemoved,
    IReadOnlyList<KubeEdge> EdgesUpserted,
    IReadOnlyList<EdgeKey> EdgesRemoved)
{
    public bool IsEmpty => NodesUpserted.Count == 0 && NodesRemoved.Count == 0 && EdgesUpserted.Count == 0 && EdgesRemoved.Count == 0;
}

/// <summary>Computes the minimal set of changes between two full graph snapshots for SignalR delta pushes.</summary>
public static class GraphDiff
{
    public static GraphDelta Compute(KubeGraph previous, KubeGraph next)
    {
        var previousNodes = previous.Nodes.ToDictionary(n => n.Id);
        var nextNodes = next.Nodes.ToDictionary(n => n.Id);

        var nodesUpserted = next.Nodes
            .Where(n => !previousNodes.TryGetValue(n.Id, out var old) || !ContentEquals(old, n))
            .ToList();
        var nodesRemoved = previousNodes.Keys.Except(nextNodes.Keys).ToList();

        var previousEdges = previous.Edges.ToDictionary(e => new EdgeKey(e.Source, e.Target, e.Relation));
        var nextEdges = next.Edges.ToDictionary(e => new EdgeKey(e.Source, e.Target, e.Relation));

        var edgesUpserted = next.Edges
            .Where(e => !previousEdges.TryGetValue(new EdgeKey(e.Source, e.Target, e.Relation), out var old) || !ContentEquals(old, e))
            .ToList();
        var edgesRemoved = previousEdges.Keys.Except(nextEdges.Keys).ToList();

        return new GraphDelta(nodesUpserted, nodesRemoved, edgesUpserted, edgesRemoved);
    }

    /// <summary>
    /// KubeNode/KubeEdge carry List/Dictionary-typed Data built fresh via LINQ on every
    /// GraphBuilder.Build call, so C#'s default record equality (reference equality on
    /// those nested collections) would treat every node as "changed" on every rebuild.
    /// Comparing serialized content instead gives real value equality cheaply.
    /// </summary>
    private static bool ContentEquals<T>(T a, T b) =>
        JsonSerializer.Serialize(a) == JsonSerializer.Serialize(b);
}
