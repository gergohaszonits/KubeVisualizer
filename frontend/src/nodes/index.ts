import type { NodeTypes } from 'reactflow'
import { NamespaceGroupNode } from './NamespaceGroupNode'
import { DeploymentNode } from './DeploymentNode'
import { ReplicaSetNode } from './ReplicaSetNode'
import { PodNode } from './PodNode'
import { ServiceNode } from './ServiceNode'
import { IngressNode } from './IngressNode'
import { ConfigMapNode } from './ConfigMapNode'
import { SecretNode } from './SecretNode'
import { WorkerNodeNode } from './WorkerNodeNode'
import { VolumeNode } from './VolumeNode'
import { PersistentVolumeClaimNode } from './PersistentVolumeClaimNode'

export const nodeTypes: NodeTypes = {
  Namespace: NamespaceGroupNode,
  Deployment: DeploymentNode,
  ReplicaSet: ReplicaSetNode,
  Pod: PodNode,
  Service: ServiceNode,
  Ingress: IngressNode,
  ConfigMap: ConfigMapNode,
  Secret: SecretNode,
  Node: WorkerNodeNode,
  Volume: VolumeNode,
  PersistentVolumeClaim: PersistentVolumeClaimNode,
}
