import type { ConfigMapNodeData } from '@/api/types'
import { Section, TagList, KeyValueList } from './shared'

export function ConfigMapDetails({ data }: { data: unknown }) {
  const d = data as ConfigMapNodeData
  return (
    <>
      <Section title={`Keys (${d.keys.length})`}>
        <TagList items={d.keys} />
      </Section>
      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
