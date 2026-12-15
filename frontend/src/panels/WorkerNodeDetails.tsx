import type { WorkerNodeData } from '@/api/types'
import { Section, Row, KeyValueList } from './shared'
import { StatusBadge } from '@/nodes/shared/StatusBadge'

export function WorkerNodeDetails({ data }: { data: unknown }) {
  const d = data as WorkerNodeData
  return (
    <>
      <Section title="Status">
        <Row label="Ready" value={<StatusBadge status={d.ready ? 'Ready' : 'NotReady'} />} />
        <Row label="Roles" value={d.roles.join(', ')} />
        <Row label="Internal IP" value={d.internalIP} />
        <Row label="Kubelet" value={d.kubeletVersion} />
        <Row label="OS Image" value={d.osImage} />
      </Section>
      <Section title="Allocatable">
        <Row label="CPU" value={d.cpuAllocatable} />
        <Row label="Memory" value={d.memoryAllocatable} />
        <Row label="Pods" value={d.podsAllocatable} />
      </Section>
      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
