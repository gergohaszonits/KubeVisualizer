using System.Collections.Concurrent;
using k8s.Models;

namespace KubeVisualizer.Api.Graph;

/// <summary>
/// In-memory cache of the latest known state of every watched resource kind, keyed by UID.
/// This is the only mutable state in the backend - owned and written to exclusively by
/// ClusterWatchService, read by GraphBuilder to produce a KubeGraph snapshot.
/// </summary>
public class ClusterSnapshot
{
    public ConcurrentDictionary<string, V1Namespace> Namespaces { get; } = new();
    public ConcurrentDictionary<string, V1Node> Nodes { get; } = new();
    public ConcurrentDictionary<string, V1Deployment> Deployments { get; } = new();
    public ConcurrentDictionary<string, V1ReplicaSet> ReplicaSets { get; } = new();
    public ConcurrentDictionary<string, V1Pod> Pods { get; } = new();
    public ConcurrentDictionary<string, V1Service> Services { get; } = new();
    public ConcurrentDictionary<string, V1Ingress> Ingresses { get; } = new();
    public ConcurrentDictionary<string, V1ConfigMap> ConfigMaps { get; } = new();
    public ConcurrentDictionary<string, V1Secret> Secrets { get; } = new();
    public ConcurrentDictionary<string, V1PersistentVolumeClaim> PersistentVolumeClaims { get; } = new();

    public object CountsSnapshot() => new
    {
        namespaces = Namespaces.Count,
        nodes = Nodes.Count,
        deployments = Deployments.Count,
        replicaSets = ReplicaSets.Count,
        pods = Pods.Count,
        services = Services.Count,
        ingresses = Ingresses.Count,
        configMaps = ConfigMaps.Count,
        secrets = Secrets.Count,
        persistentVolumeClaims = PersistentVolumeClaims.Count,
    };
}
