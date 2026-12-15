namespace KubeVisualizer.Api.Models.NodeData;

public record VolumeNodeData(
    string Namespace,
    string VolumeType,
    string? SourceName,
    IReadOnlyList<string> MountedByContainers);
