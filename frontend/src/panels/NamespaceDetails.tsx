import type { NamespaceNodeData } from '@/api/types'
import { Section, Row, KeyValueList } from './shared'

export function NamespaceDetails({ data }: { data: unknown }) {
  const d = data as NamespaceNodeData
  return (
    <>
      <Section title="Status">
        <Row label="Phase" value={d.status} />
      </Section>
      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
