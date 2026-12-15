using k8s.Models;
using KubeVisualizer.Api.Models.NodeData;

namespace KubeVisualizer.Api.Graph;

/// <summary>
/// Pure, stateless helpers that compute Kubernetes relationships (owner references,
/// label-selector matching, config/secret/volume reference scanning) from plain
/// k8s client model objects. No I/O, no k8s API calls - just data in, data out.
/// </summary>
public static class RelationshipResolver
{
    public static bool MatchesSelector(IDictionary<string, string>? selector, IDictionary<string, string>? labels)
    {
        if (selector is null || selector.Count == 0) return false;
        if (labels is null) return false;
        foreach (var (key, value) in selector)
        {
            if (!labels.TryGetValue(key, out var labelValue) || labelValue != value) return false;
        }
        return true;
    }

    public static V1ReplicaSet? FindOwner(V1Pod pod, IEnumerable<V1ReplicaSet> replicaSets)
    {
        var ownerUid = pod.Metadata.OwnerReferences?.FirstOrDefault(o => o.Kind == "ReplicaSet")?.Uid;
        if (ownerUid is null) return null;
        return replicaSets.FirstOrDefault(rs => rs.Metadata.Uid == ownerUid);
    }

    public static V1Deployment? FindOwner(V1ReplicaSet replicaSet, IEnumerable<V1Deployment> deployments)
    {
        var ownerUid = replicaSet.Metadata.OwnerReferences?.FirstOrDefault(o => o.Kind == "Deployment")?.Uid;
        if (ownerUid is null) return null;
        return deployments.FirstOrDefault(d => d.Metadata.Uid == ownerUid);
    }

    public static IEnumerable<ConfigReference> ScanConfigReferences(V1PodSpec spec)
    {
        foreach (var container in spec.Containers)
        {
            if (container.EnvFrom is not null)
            {
                foreach (var envFrom in container.EnvFrom)
                {
                    if (envFrom.ConfigMapRef?.Name is { } cmName)
                        yield return new ConfigReference("ConfigMap", cmName, null, "envFrom");
                    if (envFrom.SecretRef?.Name is { } secretName)
                        yield return new ConfigReference("Secret", secretName, null, "envFrom");
                }
            }

            if (container.Env is not null)
            {
                foreach (var env in container.Env)
                {
                    if (env.ValueFrom?.ConfigMapKeyRef is { } cmKeyRef)
                        yield return new ConfigReference("ConfigMap", cmKeyRef.Name, cmKeyRef.Key, "env");
                    if (env.ValueFrom?.SecretKeyRef is { } secretKeyRef)
                        yield return new ConfigReference("Secret", secretKeyRef.Name, secretKeyRef.Key, "env");
                }
            }
        }

        if (spec.Volumes is not null)
        {
            foreach (var volume in spec.Volumes)
            {
                if (volume.ConfigMap?.Name is { } cmVolName)
                    yield return new ConfigReference("ConfigMap", cmVolName, null, "volume");
                if (volume.Secret?.SecretName is { } secretVolName)
                    yield return new ConfigReference("Secret", secretVolName, null, "volume");
            }
        }
    }

    /// <summary>
    /// Volumes that aren't already covered by a ConfigMap/Secret "references" edge or a
    /// PersistentVolumeClaim "mounts" edge (EmptyDir, HostPath, etc.) - these get their
    /// own synthetic Volume node, since there's no real k8s resource behind them.
    /// </summary>
    public static IEnumerable<(V1Volume Volume, string Type, string? SourceName)> ScanStandaloneVolumes(V1PodSpec spec)
    {
        if (spec.Volumes is null) yield break;
        foreach (var volume in spec.Volumes)
        {
            if (volume.ConfigMap is not null || volume.Secret is not null || volume.PersistentVolumeClaim is not null) continue;
            if (volume.EmptyDir is not null)
                yield return (volume, "EmptyDir", null);
            else if (volume.HostPath is not null)
                yield return (volume, "HostPath", volume.HostPath.Path);
        }
    }

    /// <summary>PersistentVolumeClaim-backed volumes, which get a "mounts" edge straight to the real PVC node.</summary>
    public static IEnumerable<string> ScanPersistentVolumeClaimNames(V1PodSpec spec) =>
        (spec.Volumes ?? new List<V1Volume>())
            .Where(v => v.PersistentVolumeClaim is not null)
            .Select(v => v.PersistentVolumeClaim.ClaimName)
            .Distinct();

    public static IEnumerable<string> MountingContainers(V1PodSpec spec, string volumeName) =>
        spec.Containers
            .Where(c => c.VolumeMounts?.Any(vm => vm.Name == volumeName) == true)
            .Select(c => c.Name);

    /// <summary>Resolves a Service's targetPort (numeric or named) against a selected pod's container ports.</summary>
    public static (int? ContainerPort, string? ContainerName) ResolveTargetPort(V1ServicePort port, V1Pod pod)
    {
        var targetPortStr = port.TargetPort?.ToString();
        if (int.TryParse(targetPortStr, out var numericPort))
        {
            var container = pod.Spec.Containers.FirstOrDefault(c =>
                c.Ports?.Any(p => p.ContainerPort == numericPort) == true);
            return (numericPort, container?.Name);
        }

        if (!string.IsNullOrEmpty(targetPortStr))
        {
            foreach (var container in pod.Spec.Containers)
            {
                var match = container.Ports?.FirstOrDefault(p => p.Name == targetPortStr);
                if (match is not null) return (match.ContainerPort, container.Name);
            }
        }

        return (null, null);
    }
}
