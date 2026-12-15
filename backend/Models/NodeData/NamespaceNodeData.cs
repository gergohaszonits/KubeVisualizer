namespace KubeVisualizer.Api.Models.NodeData;

public record NamespaceNodeData(
    string Status,
    IReadOnlyDictionary<string, string> Labels);
