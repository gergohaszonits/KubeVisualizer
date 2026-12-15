namespace KubeVisualizer.Api.Models.NodeData;

/// <summary>
/// Deliberately never carries secret values - only key names. Values are only ever
/// returned by the explicit GET /api/resources/secret/{ns}/{name}/reveal endpoint,
/// never as part of the graph payload.
/// </summary>
public record SecretNodeData(
    string Namespace,
    string Type,
    IReadOnlyList<string> Keys,
    IReadOnlyDictionary<string, string> Labels,
    IReadOnlyDictionary<string, string> Annotations);
