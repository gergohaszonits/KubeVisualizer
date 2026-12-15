import { useMemo } from 'react'
import { useGraphStore } from '@/graph/graphStore'
import { RESOURCE_META } from '@/nodes/resourceMeta'
import type { KubeNodeType } from '@/api/types'

const SHOWN: KubeNodeType[] = ['Pod', 'Service', 'Deployment', 'Ingress', 'ConfigMap', 'Secret']

export function StatsBar() {
  const nodes = useGraphStore((s) => s.nodes)

  const counts = useMemo(() => {
    const c: Partial<Record<KubeNodeType, number>> = {}
    for (const n of nodes) {
      const t = n.type as KubeNodeType
      c[t] = (c[t] ?? 0) + 1
    }
    return c
  }, [nodes])

  return (
    <div className="flex items-center gap-3 text-xs text-muted-foreground">
      {SHOWN.map((type) => {
        const meta = RESOURCE_META[type]
        const count = counts[type] ?? 0
        return (
          <div key={type} className="flex items-center gap-1" title={meta.label}>
            <meta.icon size={12} style={{ color: meta.accent }} />
            <span className="font-medium text-foreground">{count}</span>
          </div>
        )
      })}
    </div>
  )
}
