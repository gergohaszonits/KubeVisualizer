namespace KubeVisualizer.Api.Models.NodeData;

public record ContainerPortInfo(string? Name, int ContainerPort, string Protocol);

public record ContainerInfo(
    string Name,
    string Image,
    bool Ready,
    int RestartCount,
    string State,
    IReadOnlyList<ContainerPortInfo> Ports);

/// <summary>A ConfigMap/Secret reference discovered on a pod spec, for the details panel.</summary>
public record ConfigReference(string Kind, string Name, string? Key, string Via);

public record VolumeMountInfo(string VolumeName, string ContainerName, string MountPath, bool ReadOnly);

public record ServicePortInfo(string? Name, int Port, string TargetPort, string Protocol, int? NodePort);

public record IngressPathInfo(string? Path, string? PathType, string ServiceName, string ServicePort);

public record IngressRuleInfo(string? Host, IReadOnlyList<IngressPathInfo> Paths);
