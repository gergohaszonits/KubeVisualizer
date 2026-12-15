namespace KubeVisualizer.Api.Models.NodeData;

public record ServiceNodeData(
    string Namespace,
    string Type,
    string? ClusterIP,
    IReadOnlyList<ServicePortInfo> Ports,
    IReadOnlyDictionary<string, string> Selector,
    IReadOnlyList<string> EndpointPodIps,
    IReadOnlyDictionary<string, string> Labels,
    IReadOnlyDictionary<string, string> Annotations);
