namespace KubeVisualizer.Api.Models;

public record KubeGraph(IReadOnlyList<KubeNode> Nodes, IReadOnlyList<KubeEdge> Edges);

public record KubeNode(string Id, string Type, string Name, object Data);

public record KubeEdge(string Source, string Target, string Relation, object? Data = null);
