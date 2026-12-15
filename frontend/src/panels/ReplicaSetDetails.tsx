import type { ReplicaSetNodeData } from '@/api/types'
import { Section, Row, KeyValueList } from './shared'

export function ReplicaSetDetails({ data }: { data: unknown }) {
  const d = data as ReplicaSetNodeData
  return (
    <>
      <Section title="Replicas">
        <Row label="Desired" value={d.desiredReplicas} />
        <Row label="Ready" value={d.readyReplicas} />
        <Row label="Available" value={d.availableReplicas} />
      </Section>
      <Section title="Owner">
        <Row label="Deployment" value={d.ownerDeployment} />
      </Section>
      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
