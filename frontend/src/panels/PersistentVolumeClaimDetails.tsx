import type { PersistentVolumeClaimNodeData } from '@/api/types'
import { Section, Row, KeyValueList } from './shared'
import { StatusBadge } from '@/nodes/shared/StatusBadge'

export function PersistentVolumeClaimDetails({ data }: { data: unknown }) {
  const d = data as PersistentVolumeClaimNodeData
  return (
    <>
      <Section title="Status">
        <Row label="Phase" value={<StatusBadge status={d.phase} />} />
        <Row label="Bound volume" value={d.boundVolumeName} />
      </Section>
      <Section title="Storage">
        <Row label="Requested" value={d.requestedStorage} />
        <Row label="Capacity" value={d.capacityStorage} />
        <Row label="Storage class" value={d.storageClassName ?? 'default'} />
        <Row label="Access modes" value={d.accessModes.join(', ') || '—'} />
      </Section>
      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
