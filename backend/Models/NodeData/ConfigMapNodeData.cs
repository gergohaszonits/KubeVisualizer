namespace KubeVisualizer.Api.Models.NodeData;

public record ConfigMapNodeData(
    string Namespace,
    IReadOnlyList<string> Keys,
    IReadOnlyDictionary<string, string> Labels,
    IReadOnlyDictionary<string, string> Annotations);
