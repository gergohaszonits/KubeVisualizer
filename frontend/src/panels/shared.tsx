import type { ReactNode } from 'react'
import { Badge } from '@/components/ui/badge'

export function Section({ title, children }: { title: string; children: ReactNode }) {
  return (
    <div className="mb-4">
      <div className="mb-1.5 text-[11px] font-semibold uppercase tracking-wide text-muted-foreground">{title}</div>
      <div className="space-y-1.5">{children}</div>
    </div>
  )
}

export function Row({ label, value }: { label: string; value: ReactNode }) {
  return (
    <div className="flex items-start justify-between gap-3 text-sm">
      <span className="shrink-0 text-muted-foreground">{label}</span>
      <span className="min-w-0 break-all text-right font-medium text-foreground">{value ?? '—'}</span>
    </div>
  )
}

export function KeyValueList({ entries }: { entries: Record<string, string> }) {
  const items = Object.entries(entries ?? {})
  if (items.length === 0) return <div className="text-sm text-muted-foreground">None</div>
  return (
    <div className="space-y-1">
      {items.map(([k, v]) => (
        <div key={k} className="flex items-start justify-between gap-3 text-xs">
          <span className="shrink-0 font-mono text-muted-foreground">{k}</span>
          <span className="min-w-0 break-all text-right font-mono text-foreground">{v}</span>
        </div>
      ))}
    </div>
  )
}

export function TagList({ items }: { items: string[] }) {
  if (items.length === 0) return <div className="text-sm text-muted-foreground">None</div>
  return (
    <div className="flex flex-wrap gap-1">
      {items.map((item) => (
        <Badge key={item} variant="secondary" className="font-mono text-[10px]">
          {item}
        </Badge>
      ))}
    </div>
  )
}
