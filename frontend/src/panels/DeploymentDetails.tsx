import type { DeploymentNodeData } from '@/api/types'
import { Section, Row, KeyValueList, TagList } from './shared'

export function DeploymentDetails({ data }: { data: unknown }) {
  const d = data as DeploymentNodeData
  return (
    <>
      <Section title="Replicas">
        <Row label="Desired" value={d.desiredReplicas} />
        <Row label="Ready" value={d.readyReplicas} />
        <Row label="Available" value={d.availableReplicas} />
        <Row label="Updated" value={d.updatedReplicas} />
      </Section>
      <Section title="Strategy">
        <Row label="Type" value={d.strategy} />
        {d.latestReplicaSetName && <Row label="Latest ReplicaSet" value={d.latestReplicaSetName} />}
      </Section>
      <Section title="Images">
        <TagList items={d.images} />
      </Section>
      <Section title="Selector">
        <KeyValueList entries={d.selector} />
      </Section>
      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
