import { useState } from 'react'
import { Eye, EyeOff, Loader2 } from 'lucide-react'
import type { SecretNodeData } from '@/api/types'
import { revealSecret } from '@/api/client'
import { Section, Row, KeyValueList } from './shared'
import { Button } from '@/components/ui/button'

export function SecretDetails({ data }: { data: unknown }) {
  const d = data as SecretNodeData & { label: string }
  const [values, setValues] = useState<Record<string, string> | null>(null)
  const [revealed, setRevealed] = useState<Set<string>>(new Set())
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function toggleReveal(key: string) {
    if (revealed.has(key)) {
      setRevealed((prev) => {
        const next = new Set(prev)
        next.delete(key)
        return next
      })
      return
    }

    if (!values) {
      setLoading(true)
      setError(null)
      try {
        const res = await revealSecret(d.namespace, d.label)
        setValues(res.keys)
      } catch {
        setError('Failed to reveal secret. It may have been deleted.')
        setLoading(false)
        return
      }
      setLoading(false)
    }

    setRevealed((prev) => new Set(prev).add(key))
  }

  return (
    <>
      <Section title="Overview">
        <Row label="Type" value={d.type} />
      </Section>

      <Section title={`Keys (${d.keys.length}) · Values hidden by default`}>
        <div className="space-y-1.5">
          {d.keys.map((key) => (
            <div key={key} className="flex items-center justify-between gap-2 rounded-md border border-border px-2 py-1.5">
              <div className="min-w-0 flex-1">
                <div className="font-mono text-xs text-foreground">{key}</div>
                {revealed.has(key) && values && (
                  <div className="mt-0.5 truncate break-all font-mono text-[11px] text-amber-400" title={values[key]}>
                    {values[key]}
                  </div>
                )}
              </div>
              <button
                onClick={() => toggleReveal(key)}
                className="shrink-0 rounded p-1 text-muted-foreground hover:bg-accent hover:text-foreground"
                title={revealed.has(key) ? 'Hide value' : 'Reveal value'}
              >
                {loading && !values ? (
                  <Loader2 size={14} className="animate-spin" />
                ) : revealed.has(key) ? (
                  <EyeOff size={14} />
                ) : (
                  <Eye size={14} />
                )}
              </button>
            </div>
          ))}
        </div>
        {error && <div className="mt-2 text-xs text-destructive">{error}</div>}
        {values && (
          <Button
            variant="ghost"
            size="sm"
            className="mt-2 h-7 text-xs text-muted-foreground"
            onClick={() => setRevealed(new Set())}
          >
            Hide all
          </Button>
        )}
      </Section>

      <Section title="Labels">
        <KeyValueList entries={d.labels} />
      </Section>
    </>
  )
}
