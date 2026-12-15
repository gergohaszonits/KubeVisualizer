using KubeVisualizer.Api.Graph;
using Microsoft.AspNetCore.SignalR;

namespace KubeVisualizer.Api.Hubs;

/// <summary>
/// Read-only push channel: the server is the only side that ever sends meaningful
/// messages (GraphSnapshot / NodesUpserted / NodesRemoved / EdgesUpserted / EdgesRemoved).
/// Clients don't call any hub methods - they just listen.
/// </summary>
public class ClusterHub(GraphCache graphCache) : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("GraphSnapshot", graphCache.Current);
        await base.OnConnectedAsync();
    }
}
