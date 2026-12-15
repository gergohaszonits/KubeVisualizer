namespace KubeVisualizer.Api.Models.NodeData;

public record PersistentVolumeClaimNodeData(
    string Namespace,
    string Phase,
    string? RequestedStorage,
    string? CapacityStorage,
    string? StorageClassName,
    IReadOnlyList<string> AccessModes,
    string? BoundVolumeName,
    IReadOnlyDictionary<string, string> Labels);
