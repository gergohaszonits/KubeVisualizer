import {
  Boxes,
  Box,
  Network,
  Globe,
  FileText,
  Lock,
  Server,
  Layers,
  Database,
  HardDrive,
  type LucideIcon,
} from 'lucide-react'
import type { KubeNodeType } from '@/api/types'

export const RESOURCE_META: Record<KubeNodeType, { icon: LucideIcon; accent: string; label: string }> = {
  Namespace: { icon: Layers, accent: 'var(--color-k8s-namespace)', label: 'Namespace' },
  Deployment: { icon: Boxes, accent: 'var(--color-k8s-deployment)', label: 'Deployment' },
  ReplicaSet: { icon: Layers, accent: 'var(--color-k8s-replicaset)', label: 'ReplicaSet' },
  Pod: { icon: Box, accent: 'var(--color-k8s-pod)', label: 'Pod' },
  Service: { icon: Network, accent: 'var(--color-k8s-service)', label: 'Service' },
  Ingress: { icon: Globe, accent: 'var(--color-k8s-ingress)', label: 'Ingress' },
  ConfigMap: { icon: FileText, accent: 'var(--color-k8s-configmap)', label: 'ConfigMap' },
  Secret: { icon: Lock, accent: 'var(--color-k8s-secret)', label: 'Secret' },
  Node: { icon: Server, accent: 'var(--color-k8s-node)', label: 'Node' },
  Volume: { icon: Database, accent: 'var(--color-k8s-volume)', label: 'Volume' },
  PersistentVolumeClaim: { icon: HardDrive, accent: 'var(--color-k8s-persistentvolumeclaim)', label: 'PVC' },
}
