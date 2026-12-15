import { useEffect, useState } from 'react'
import { Layers } from 'lucide-react'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select'
import { fetchNamespaces, type NamespaceSummary } from '@/api/client'
import { useUiStore } from '@/graph/uiStore'

export function NamespaceFilter() {
  const [namespaces, setNamespaces] = useState<NamespaceSummary[]>([])
  const namespaceFilter = useUiStore((s) => s.namespaceFilter)
  const setNamespaceFilter = useUiStore((s) => s.setNamespaceFilter)

  useEffect(() => {
    fetchNamespaces().then(setNamespaces).catch(() => {})
  }, [])

  return (
    <Select value={namespaceFilter} onValueChange={(v) => setNamespaceFilter(v ?? 'all')}>
      <SelectTrigger size="sm" className="h-8 w-[180px] gap-1.5 bg-secondary/60 text-xs">
        <Layers size={13} className="text-muted-foreground" />
        <SelectValue placeholder="Namespace" />
      </SelectTrigger>
      <SelectContent>
        <SelectItem value="all">All namespaces</SelectItem>
        {namespaces.map((ns) => (
          <SelectItem key={ns.name} value={ns.name}>
            {ns.name} <span className="text-muted-foreground">({ns.podCount})</span>
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  )
}
