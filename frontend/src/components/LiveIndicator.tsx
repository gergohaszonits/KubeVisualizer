import { cn } from '@/lib/utils'
import { useUiStore } from '@/graph/uiStore'

export function LiveIndicator() {
  const live = useUiStore((s) => s.live)
  return (
    <div className="flex items-center gap-1.5 rounded-full bg-secondary/60 px-2.5 py-1 text-xs font-medium">
      <span className="relative flex h-2 w-2">
        {live && (
          <span className="absolute inline-flex h-full w-full animate-ping rounded-full bg-emerald-400 opacity-75" />
        )}
        <span
          className={cn('relative inline-flex h-2 w-2 rounded-full', live ? 'bg-emerald-400' : 'bg-muted-foreground')}
        />
      </span>
      <span className={live ? 'text-emerald-400' : 'text-muted-foreground'}>{live ? 'Live' : 'Offline'}</span>
    </div>
  )
}
