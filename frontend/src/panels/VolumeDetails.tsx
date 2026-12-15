import type { VolumeNodeData } from '@/api/types'
import { Section, Row, TagList } from './shared'

export function VolumeDetails({ data }: { data: unknown }) {
  const d = data as VolumeNodeData
  return (
    <>
      <Section title="Overview">
        <Row label="Type" value={d.volumeType} />
        <Row label="Source" value={d.sourceName} />
      </Section>
      <Section title="Mounted by">
        <TagList items={d.mountedByContainers} />
      </Section>
    </>
  )
}
