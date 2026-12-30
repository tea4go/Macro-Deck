// 只接受主机根地址，避免向其他路径或端口误发配对信息。
export function endpoint(input: string, secure: boolean): string {
  const scheme = secure ? 'https://' : 'http://'
  const raw = input.trim()
  const parts = (raw.startsWith(scheme) ? raw.slice(scheme.length) : raw).replace(/\/$/, '').split(':')
  if (parts.length > 2 || !/^[a-zA-Z0-9][a-zA-Z0-9.-]{0,127}$/.test(parts[0])) return ''
  const port = parts.length === 2 ? parts[1] : secure ? '8194' : '8193'
  if (!/^[1-9]\d{0,4}$/.test(port) || Number(port) > 65535 || port === (secure ? '8193' : '8194')) return ''
  return scheme + parts[0].toLowerCase() + ':' + port
}

// 调用前已校验节点声明，因此普通点击不会额外收到按下和松开反馈。
export function touchDuration(event: string, kind: string): number {
  if (event === 'long-press') return 50
  if (event === 'press-start' || event === 'press-end') return 15
  if (event === 'press' || event === 'tap' || event === 'double-press') return 15
  return event === 'change' && kind === 'ui.toggle' ? 15 : 0
}

// 主动断开或连接尚未完成时禁止重复连接。
export function resumeAction(enabled: boolean, busy: boolean, online: boolean): string {
  if (!enabled || busy) return 'skip'
  return online ? 'check' : 'connect'
}

// 只生成配对主机下的资源路径，节点不能指定下载域名。
export function imagePath(id: string, hash: string): string {
  if (!id || id === '.' || id === '..') return ''
  const version = hash ? '?v=' + encodeURIComponent(hash) : ''
  return '/api/ui/resources/' + encodeURIComponent(id) + version
}

// 票据仅用于一次握手，不写入日志或持久化配置。
export function socketUrl(base: string, ticket: string): string {
  return base.replace(/^http/, 'ws') + '/ws/ui?ticket=' + encodeURIComponent(ticket)
}

// 使用独立流水号匹配应答，不能依赖多个组件的响应顺序。
export function request(id: string, type: string, payload: Object): string {
  return JSON.stringify({ protocolVersion: 1, kind: 'request', id, type, payload })
}

// 仅保留渲染和事件分发所需的主机字段。
export interface Widget {
  id: string
  positionX: number
  positionY: number
  width: number
  height: number
  type: string
}

export interface Folder {
  id: string
  name: string
  parentId?: string
  isDefault?: boolean
  columns?: number
  rows?: number
  widgets: Widget[]
}

export interface Profile {
  id: string
  name: string
  defaultColumns: number
  defaultRows: number
}

// 处理直接节点和带 root 的文档两种树结构。
export interface UiNode {
  id: string
  type: string
  root?: UiNode
  // 提供者可给出不支持的自定义节点的替代树。
  fallback?: UiNode
  properties?: Record<string, Object>
  children?: UiNode[]
}

// 纯文本直接展示，翻译引用从主机当前语言的词典解析。
export function labelOf(node: UiNode, dictionary: Record<string, string>): string {
  const text = node.properties?.['text']
  if (typeof text === 'string') return text
  const ref = (text as Record<string, Object> | undefined)?.['$localized'] as Record<string, Object> | undefined
  if (!ref) return ''
  const key = String(ref['scope']) + ':' + String(ref['key'])
  return dictionary[key] ?? ''
}

// 组件类型带 ui 命名空间，不能使用外层 Widget 的展示名判断。
export function control(nodes: UiNode[], kind: string): UiNode | undefined {
  return nodes.find(n => n.type === 'ui.' + kind)
}

export interface Operation {
  op: string
  nodeId: string
  // 结构补丁按父节点和子序号定位，插入时没有旧节点。
  parentId?: string
  index?: number
  node?: UiNode
  properties?: Record<string, Object>
  removedProperties?: string[]
}

export interface Patch {
  fromRevision: number
  toRevision: number
  operations: Operation[]
}

// 一个批次原子更新，丢帧、重名或非法移动时退回主机快照。
export function patchTree(tree: UiNode, revision: number, patch: Patch): UiNode | undefined {
  if (patch.fromRevision !== revision || patch.toRevision <= revision || !Array.isArray(patch.operations)) return undefined
  let next = JSON.parse(JSON.stringify(tree)) as UiNode
  let nodes = flatten(next)
  for (const op of patch.operations) {
    const node = nodes.find(n => n.id === op.nodeId)
    if (op.op !== 'set-properties') {
      // 移动时先摘除再找新父节点，避免把节点移入自己的子树。
      const parent = nodes.find(n => n.children?.some(c => c.id === op.nodeId))
      const index = parent?.children?.findIndex(c => c.id === op.nodeId) ?? -1
      const fresh = op.node ? JSON.parse(JSON.stringify(op.node)) as UiNode : undefined
      if (op.op === 'replace-node' && fresh && node) {
        if (node === next && fresh.id === next.id) next = fresh
        else if (parent?.children && index >= 0) parent.children[index] = fresh
        else return undefined
      } else {
        if (op.op === 'move-node' || op.op === 'remove-node') {
          if (!parent?.children || index < 0) return undefined
          parent.children.splice(index, 1)
        }
        if (op.op === 'insert-node' || op.op === 'move-node') {
          const destination = flatten(next).find(n => n.id === op.parentId)
          const child = op.op === 'move-node' ? node : fresh
          if (!destination || !child) return undefined
          const items: UiNode[] = destination.children ?? []
          const at = op.index ?? items.length
          if (!Number.isInteger(at) || at < 0 || at > items.length) return undefined
          items.splice(at, 0, child)
          destination.children = items
        } else if (op.op !== 'remove-node') return undefined
      }
      // 每一步重建索引，后续补丁可以引用本批新增的控件。
      nodes = flatten(next)
      const ids = new Set<string>()
      for (const item of nodes) {
        if (!item.id || !item.type || ids.has(item.id)) return undefined
        ids.add(item.id)
      }
      continue
    }
    if (!node) return undefined
    const props = node.properties ?? {}
    if (op.properties) {
      for (const key of Object.keys(op.properties)) {
        if (key === '__proto__' || key === 'constructor') return undefined
        props[key] = op.properties[key]
      }
    }
    for (const key of op.removedProperties ?? []) delete props[key]
    node.properties = props
  }
  return next
}

// 限制遍历深度，忽略禁用区域中的交互目标。
export function flatten(root: UiNode, interactive: boolean = false, depth: number = 0): UiNode[] {
  if (!root || depth > 32) return []
  const modifiers = root.properties?.['modifiers'] as Record<string, Object> | undefined
  if (interactive && modifiers?.['disabled'] === true) return []
  let result: UiNode[] = [root]
  for (const child of root.children ?? []) result = result.concat(flatten(child, interactive, depth + 1))
  // 降级内容也需要接收补丁和交互。
  if (root.fallback) result = result.concat(flatten(root.fallback, interactive, depth + 1))
  return result
}

// 仅向声明了事件的节点派发，避免把文本或占位组件当作宏按钮。
export function target(root: UiNode, event: string, id?: string): UiNode | undefined {
  return flatten(root, true).find(node => {
    const events = node.properties?.['events']
    return (!id || node.id === id) && Array.isArray(events) && events.includes(event)
  })
}

// 组件会话使用当前树版本，未提供的事件参数从 JSON 中省略。
export function interaction(sessionId: string, revision: number, nodeId: string, name: string, data?: number | boolean): Object {
  return [{ sessionId, revision, nodeId, name, data }]
}
