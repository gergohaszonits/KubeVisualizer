import * as signalR from '@microsoft/signalr'
import type { KubeEdge, KubeGraph, KubeNode } from './types'

export interface ClusterHubHandlers {
  onGraphSnapshot: (graph: KubeGraph) => void
  onNodesUpserted: (nodes: KubeNode[]) => void
  onNodesRemoved: (ids: string[]) => void
  onEdgesUpserted: (edges: KubeEdge[]) => void
  onEdgesRemoved: (keys: { source: string; target: string; relation: string }[]) => void
  onConnectionStateChange: (connected: boolean) => void
}

export function connectClusterHub(handlers: ClusterHubHandlers): signalR.HubConnection {
  const connection = new signalR.HubConnectionBuilder()
    .withUrl('/hubs/cluster')
    .withAutomaticReconnect([0, 1000, 2000, 5000, 10000])
    .build()

  connection.on('GraphSnapshot', handlers.onGraphSnapshot)
  connection.on('NodesUpserted', handlers.onNodesUpserted)
  connection.on('NodesRemoved', handlers.onNodesRemoved)
  connection.on('EdgesUpserted', handlers.onEdgesUpserted)
  connection.on('EdgesRemoved', handlers.onEdgesRemoved)

  connection.onreconnecting(() => handlers.onConnectionStateChange(false))
  connection.onreconnected(() => handlers.onConnectionStateChange(true))
  connection.onclose(() => handlers.onConnectionStateChange(false))

  connection
    .start()
    .then(() => handlers.onConnectionStateChange(true))
    .catch(() => handlers.onConnectionStateChange(false))

  return connection
}
