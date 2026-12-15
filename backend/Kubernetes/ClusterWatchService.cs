using System.Threading.Channels;
using k8s;
using k8s.Autorest;
using k8s.Models;
using KubeVisualizer.Api.Graph;
using KubeVisualizer.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace KubeVisualizer.Api.Kubernetes;

/// <summary>
/// Owns the cluster snapshot's lifecycle: lists every watched resource kind at startup,
/// then keeps it live via per-kind watches, coalescing rapid changes into a single
/// debounced graph rebuild + SignalR broadcast rather than reacting to every event.
/// </summary>
public class ClusterWatchService(
    IKubernetes client,
    ClusterSnapshot snapshot,
    GraphCache graphCache,
    IHubContext<ClusterHub> hub,
    ILogger<ClusterWatchService> logger)
    : BackgroundService
{
    private readonly Channel<bool> _changeSignal = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await LoadInitialStateAsync(stoppingToken);
        graphCache.Set(GraphBuilder.Build(snapshot));
        logger.LogInformation("Initial graph built: {Nodes} nodes, {Edges} edges",
            graphCache.Current.Nodes.Count, graphCache.Current.Edges.Count);

        var watchLoops = new[]
        {
            RunWatchLoopAsync<V1Namespace>("Namespace",
                ct => client.CoreV1.WatchListNamespaceAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.Namespaces, type, item), stoppingToken),
            RunWatchLoopAsync<V1Node>("Node",
                ct => client.CoreV1.WatchListNodeAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.Nodes, type, item), stoppingToken),
            RunWatchLoopAsync<V1Deployment>("Deployment",
                ct => client.AppsV1.WatchListDeploymentForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.Deployments, type, item), stoppingToken),
            RunWatchLoopAsync<V1ReplicaSet>("ReplicaSet",
                ct => client.AppsV1.WatchListReplicaSetForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.ReplicaSets, type, item), stoppingToken),
            RunWatchLoopAsync<V1Pod>("Pod",
                ct => client.CoreV1.WatchListPodForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.Pods, type, item), stoppingToken),
            RunWatchLoopAsync<V1Service>("Service",
                ct => client.CoreV1.WatchListServiceForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.Services, type, item), stoppingToken),
            RunWatchLoopAsync<V1Ingress>("Ingress",
                ct => client.NetworkingV1.WatchListIngressForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.Ingresses, type, item), stoppingToken),
            RunWatchLoopAsync<V1ConfigMap>("ConfigMap",
                ct => client.CoreV1.WatchListConfigMapForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.ConfigMaps, type, item), stoppingToken),
            RunWatchLoopAsync<V1Secret>("Secret",
                ct => client.CoreV1.WatchListSecretForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.Secrets, type, item), stoppingToken),
            RunWatchLoopAsync<V1PersistentVolumeClaim>("PersistentVolumeClaim",
                ct => client.CoreV1.WatchListPersistentVolumeClaimForAllNamespacesAsync(cancellationToken: ct),
                (type, item) => Apply(snapshot.PersistentVolumeClaims, type, item), stoppingToken),
            RunBroadcastLoopAsync(stoppingToken),
        };

        await Task.WhenAll(watchLoops);
    }

    private void Apply<T>(System.Collections.Concurrent.ConcurrentDictionary<string, T> dict, WatchEventType type, T item)
        where T : IMetadata<V1ObjectMeta>
    {
        if (type == WatchEventType.Deleted) dict.TryRemove(item.Metadata.Uid, out _);
        else dict[item.Metadata.Uid] = item;
        _changeSignal.Writer.TryWrite(true);
    }

    /// <summary>
    /// Runs one kind's watch indefinitely, relisting and re-watching with a short backoff
    /// whenever the underlying stream ends or errors (k8s watches are periodically closed
    /// by the API server - this is expected, not exceptional).
    /// </summary>
    private async Task RunWatchLoopAsync<TItem>(
        string kindName,
        Func<CancellationToken, IAsyncEnumerable<(WatchEventType, TItem)>> startWatch,
        Action<WatchEventType, TItem> onEvent,
        CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await foreach (var (type, item) in startWatch(ct))
                {
                    onEvent(type, item);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Watch loop for {Kind} ended, restarting in 2s", kindName);
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), ct);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }

    private async Task RunBroadcastLoopAsync(CancellationToken ct)
    {
        while (await _changeSignal.Reader.WaitToReadAsync(ct))
        {
            while (_changeSignal.Reader.TryRead(out _)) { }
            await Task.Delay(TimeSpan.FromMilliseconds(500), ct);
            while (_changeSignal.Reader.TryRead(out _)) { }

            var previous = graphCache.Current;
            var next = GraphBuilder.Build(snapshot);
            var delta = GraphDiff.Compute(previous, next);
            graphCache.Set(next);

            if (delta.IsEmpty) continue;

            if (delta.NodesUpserted.Count > 0) await hub.Clients.All.SendAsync("NodesUpserted", delta.NodesUpserted, ct);
            if (delta.NodesRemoved.Count > 0) await hub.Clients.All.SendAsync("NodesRemoved", delta.NodesRemoved, ct);
            if (delta.EdgesUpserted.Count > 0) await hub.Clients.All.SendAsync("EdgesUpserted", delta.EdgesUpserted, ct);
            if (delta.EdgesRemoved.Count > 0) await hub.Clients.All.SendAsync("EdgesRemoved", delta.EdgesRemoved, ct);

            logger.LogInformation(
                "Broadcast graph delta: +{NodesUpserted}/-{NodesRemoved} nodes, +{EdgesUpserted}/-{EdgesRemoved} edges",
                delta.NodesUpserted.Count, delta.NodesRemoved.Count, delta.EdgesUpserted.Count, delta.EdgesRemoved.Count);
        }
    }

    private async Task LoadInitialStateAsync(CancellationToken ct)
    {
        logger.LogInformation("Loading initial cluster state...");

        var namespaces = await client.CoreV1.ListNamespaceAsync(cancellationToken: ct);
        foreach (var n in namespaces.Items) snapshot.Namespaces[n.Metadata.Uid] = n;

        var nodes = await client.CoreV1.ListNodeAsync(cancellationToken: ct);
        foreach (var n in nodes.Items) snapshot.Nodes[n.Metadata.Uid] = n;

        var deployments = await client.AppsV1.ListDeploymentForAllNamespacesAsync(cancellationToken: ct);
        foreach (var d in deployments.Items) snapshot.Deployments[d.Metadata.Uid] = d;

        var replicaSets = await client.AppsV1.ListReplicaSetForAllNamespacesAsync(cancellationToken: ct);
        foreach (var r in replicaSets.Items) snapshot.ReplicaSets[r.Metadata.Uid] = r;

        var pods = await client.CoreV1.ListPodForAllNamespacesAsync(cancellationToken: ct);
        foreach (var p in pods.Items) snapshot.Pods[p.Metadata.Uid] = p;

        var services = await client.CoreV1.ListServiceForAllNamespacesAsync(cancellationToken: ct);
        foreach (var s in services.Items) snapshot.Services[s.Metadata.Uid] = s;

        var ingresses = await client.NetworkingV1.ListIngressForAllNamespacesAsync(cancellationToken: ct);
        foreach (var i in ingresses.Items) snapshot.Ingresses[i.Metadata.Uid] = i;

        var configMaps = await client.CoreV1.ListConfigMapForAllNamespacesAsync(cancellationToken: ct);
        foreach (var c in configMaps.Items) snapshot.ConfigMaps[c.Metadata.Uid] = c;

        var secrets = await client.CoreV1.ListSecretForAllNamespacesAsync(cancellationToken: ct);
        foreach (var s in secrets.Items) snapshot.Secrets[s.Metadata.Uid] = s;

        var pvcs = await client.CoreV1.ListPersistentVolumeClaimForAllNamespacesAsync(cancellationToken: ct);
        foreach (var p in pvcs.Items) snapshot.PersistentVolumeClaims[p.Metadata.Uid] = p;

        logger.LogInformation(
            "Initial cluster state loaded: {Namespaces} namespaces, {Nodes} nodes, {Deployments} deployments, " +
            "{ReplicaSets} replicaSets, {Pods} pods, {Services} services, {Ingresses} ingresses, " +
            "{ConfigMaps} configMaps, {Secrets} secrets, {Pvcs} pvcs",
            snapshot.Namespaces.Count, snapshot.Nodes.Count, snapshot.Deployments.Count,
            snapshot.ReplicaSets.Count, snapshot.Pods.Count, snapshot.Services.Count,
            snapshot.Ingresses.Count, snapshot.ConfigMaps.Count, snapshot.Secrets.Count,
            snapshot.PersistentVolumeClaims.Count);
    }
}
