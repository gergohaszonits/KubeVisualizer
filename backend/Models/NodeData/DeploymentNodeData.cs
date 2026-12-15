namespace KubeVisualizer.Api.Models.NodeData;

public record DeploymentNodeData(
    string Namespace,
    int DesiredReplicas,
    int ReadyReplicas,
    int AvailableReplicas,
    int UpdatedReplicas,
    string Strategy,
    IReadOnlyDictionary<string, string> Selector,
    IReadOnlyList<string> Images,
    string? LatestReplicaSetName,
    IReadOnlyDictionary<string, string> Labels,
    IReadOnlyDictionary<string, string> Annotations);
