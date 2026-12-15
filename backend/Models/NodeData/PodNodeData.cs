namespace KubeVisualizer.Api.Models.NodeData;

public record PodNodeData(
    string Namespace,
    string Phase,
    string? PodIP,
    string? HostIP,
    string? NodeName,
    int RestartCount,
    IReadOnlyList<ContainerInfo> Containers,
    IReadOnlyList<ConfigReference> ConfigReferences,
    IReadOnlyList<VolumeMountInfo> Volumes,
    IReadOnlyDictionary<string, string> Labels,
    IReadOnlyDictionary<string, string> Annotations);
