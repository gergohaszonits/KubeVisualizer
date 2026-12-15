namespace KubeVisualizer.Api.Models.NodeData;

public record ReplicaSetNodeData(
    string Namespace,
    int DesiredReplicas,
    int ReadyReplicas,
    int AvailableReplicas,
    string? OwnerDeployment,
    IReadOnlyDictionary<string, string> Labels);
