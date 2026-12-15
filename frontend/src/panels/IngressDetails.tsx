import type { IngressNodeData } from '@/api/types'
import { Section, Row, KeyValueList } from './shared'

export function IngressDetails({ data }: { data: unknown }) {
  const d = data as IngressNodeData
  return (
    <>
      <Section title="Overview">
        <Row label="Class" value={d.ingressClass} />
      </Section>

      <Section title="Rules">
        <div className="space-y-2">
          {d.rules.map((rule, i) => (
            <div key={i} className="rounded-lg border border-border p-2">
              <div className="mb-1 text-xs font-semibold text-foreground">{rule.host ?? '*'}</div>
              {rule.paths.map((p, j) => (
                <div key={j} className="text-[11px] text-muted-foreground">
                  {p.path ?? '/'} → {p.serviceName}:{p.servicePort}
                </div>
              ))}
            </div>
          ))}
        </div>
      </Section>

      {d.loadBalancerIngressIps.length > 0 && (
        <Section title="Load balancer">
          <Row label="Address" value={d.loadBalancerIngressIps.join(', ')} />
        </Section>
      )}

      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
