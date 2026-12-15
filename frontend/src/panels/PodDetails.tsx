import type { PodNodeData } from '@/api/types'
import { Section, Row, KeyValueList } from './shared'
import { StatusBadge } from '@/nodes/shared/StatusBadge'

export function PodDetails({ data }: { data: unknown }) {
  const d = data as PodNodeData
  return (
    <>
      <Section title="Status">
        <Row label="Phase" value={<StatusBadge status={d.phase} />} />
        <Row label="Pod IP" value={d.podIP} />
        <Row label="Host IP" value={d.hostIP} />
        <Row label="Node" value={d.nodeName} />
        <Row label="Restarts" value={d.restartCount} />
      </Section>

      <Section title="Containers">
        <div className="space-y-3">
          {d.containers.map((c) => (
            <div key={c.name} className="rounded-lg border border-border p-2">
              <div className="mb-1 flex items-center justify-between">
                <span className="text-xs font-semibold text-foreground">{c.name}</span>
                <StatusBadge status={c.state} />
              </div>
              <div className="truncate text-[11px] text-muted-foreground" title={c.image}>
                {c.image}
              </div>
              {c.ports.length > 0 && (
                <div className="mt-1 text-[11px] text-muted-foreground">
                  Ports: {c.ports.map((p) => `${p.name ?? ''}:${p.containerPort}/${p.protocol}`).join(', ')}
                </div>
              )}
              <div className="mt-1 text-[11px] text-muted-foreground">Restarts: {c.restartCount}</div>
            </div>
          ))}
        </div>
      </Section>

      {d.configReferences.length > 0 && (
        <Section title="Config / Secret references">
          <div className="space-y-1">
            {d.configReferences.map((ref, i) => (
              <div key={i} className="text-xs">
                <span className="text-muted-foreground">{ref.kind} </span>
                <span className="font-medium text-foreground">{ref.name}</span>
                {ref.key && <span className="text-muted-foreground"> [{ref.key}]</span>}
                <span className="text-muted-foreground"> via {ref.via}</span>
              </div>
            ))}
          </div>
        </Section>
      )}

      {d.volumes.length > 0 && (
        <Section title="Volume mounts">
          <div className="space-y-1">
            {d.volumes.map((v, i) => (
              <div key={i} className="text-xs">
                <span className="font-medium text-foreground">{v.volumeName}</span>
                <span className="text-muted-foreground"> in {v.containerName} at {v.mountPath}</span>
                {v.readOnly && <span className="text-muted-foreground"> (ro)</span>}
              </div>
            ))}
          </div>
        </Section>
      )}

      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
