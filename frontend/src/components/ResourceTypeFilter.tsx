import { ListFilter } from 'lucide-react'
import {
  DropdownMenu,
  DropdownMenuCheckboxItem,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Button } from '@/components/ui/button'
import { TOGGLEABLE_TYPES, useUiStore } from '@/graph/uiStore'
import { RESOURCE_META } from '@/nodes/resourceMeta'

export function ResourceTypeFilter() {
  const visibility = useUiStore((s) => s.resourceTypeVisibility)
  const toggle = useUiStore((s) => s.toggleResourceType)

  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        render={
          <Button variant="secondary" size="sm" className="h-8 gap-1.5 text-xs">
            <ListFilter size={13} />
            Resources
          </Button>
        }
      />
      <DropdownMenuContent align="start" className="w-48">
        <DropdownMenuGroup>
          <DropdownMenuLabel className="text-[10px] uppercase tracking-wide text-muted-foreground">
            Show resource types
          </DropdownMenuLabel>
          <DropdownMenuSeparator />
          {TOGGLEABLE_TYPES.map((type) => {
            const meta = RESOURCE_META[type]
            return (
              <DropdownMenuCheckboxItem
                key={type}
                checked={visibility[type]}
                onCheckedChange={() => toggle(type)}
                onSelect={(e) => e.preventDefault()}
                className="gap-2 text-xs"
              >
                <meta.icon size={13} style={{ color: meta.accent }} />
                {meta.label}
              </DropdownMenuCheckboxItem>
            )
          })}
        </DropdownMenuGroup>
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
