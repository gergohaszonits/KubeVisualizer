import type { ServiceNodeData } from '@/api/types'
import { Section, Row, KeyValueList, TagList } from './shared'

export function ServiceDetails({ data }: { data: unknown }) {
  const d = data as ServiceNodeData
  return (
    <>
      <Section title="Overview">
        <Row label="Type" value={d.type} />
        <Row label="Cluster IP" value={d.clusterIP} />
      </Section>

      <Section title="Ports">
        <div className="space-y-1">
          {d.ports.map((p, i) => (
            <div key={i} className="flex items-center justify-between text-xs">
              <span className="text-muted-foreground">{p.name ?? `port-${i}`}</span>
              <span className="font-mono text-foreground">
                {p.port} → {p.targetPort} {p.nodePort ? `(node ${p.nodePort})` : ''}
              </span>
            </div>
          ))}
        </div>
      </Section>

      <Section title="Selector">
        <KeyValueList entries={d.selector} />
      </Section>

      <Section title="Endpoints">
        <TagList items={d.endpointPodIps} />
      </Section>

      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
