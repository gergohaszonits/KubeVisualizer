namespace KubeVisualizer.Api.Models.NodeData;

/// <summary>Represents a Kubernetes worker/control-plane Node object (cluster-scoped).</summary>
public record WorkerNodeData(
    bool Ready,
    IReadOnlyList<string> Roles,
    string KubeletVersion,
    string? InternalIP,
    string OsImage,
    string? CpuAllocatable,
    string? MemoryAllocatable,
    string? PodsAllocatable,
    IReadOnlyDictionary<string, string> Labels);
