namespace KubeVisualizer.Api.Models.NodeData;

public record IngressNodeData(
    string Namespace,
    string? IngressClass,
    IReadOnlyList<IngressRuleInfo> Rules,
    IReadOnlyList<string> LoadBalancerIngressIps,
    IReadOnlyDictionary<string, string> Labels,
    IReadOnlyDictionary<string, string> Annotations);
