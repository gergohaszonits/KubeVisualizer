import type { KubeGraph } from './types'

async function getJson<T>(url: string): Promise<T> {
  const res = await fetch(url)
  if (!res.ok) throw new Error(`${url} -> ${res.status}`)
  return res.json() as Promise<T>
}

export function fetchClusterGraph(): Promise<KubeGraph> {
  return getJson<KubeGraph>('/api/cluster')
}

export interface NamespaceSummary {
  name: string
  podCount: number
}

export function fetchNamespaces(): Promise<NamespaceSummary[]> {
  return getJson<NamespaceSummary[]>('/api/namespaces')
}

export function revealSecret(namespace: string, name: string): Promise<{ keys: Record<string, string> }> {
  return getJson(`/api/resources/secret/${encodeURIComponent(namespace)}/${encodeURIComponent(name)}/reveal`)
}
