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
  // 比较主机配置时排除位置和尺寸变化。
  data?: string
  id: string
  positionX: number
  positionY: number
  width: number
  height: number
  type: string
}

export interface Folder {
  // 背景只属于当前页面。
  backgroundColor?: string
  id: string
  name: string
  parentId?: string
  isDefault?: boolean
  columns?: number
  rows?: number
  widgets: Widget[]
}

// 将层级信息和可见行一起交给菜单，避免在组件中递归构建。
export interface FolderRow {
  folder: Folder
  depth: number
  branch: boolean
}

// 先按父级分组，保留主机返回的同级顺序。缺失父级时提升为根。
export function folderRows(folders: Folder[], collapsed: string[]): FolderRow[] {
  const ids = new Set<string>(folders.map(f => f.id))
  const children = new Map<string, Folder[]>()
  for (const f of folders) {
    const parent = f.parentId && ids.has(f.parentId) ? f.parentId : ''
    const siblings: Folder[] = children.get(parent) ?? []
    siblings.push(f)
    children.set(parent, siblings)
  }
  // 折叠的后代也要标记为已访问，防止补救循环引用时重新显示。
  const seen = new Set<string>()
  const rows: FolderRow[] = []
  const roots: Folder[] = children.get('') ?? []
  for (const root of roots.concat(folders)) {
    if (seen.has(root.id)) continue
    // 显式栈支持深目录，负深度表示祖先已折叠。
    const stack: Folder[] = [root]
    const depths: number[] = [0]
    while (stack.length > 0) {
      const f = stack.pop()!
      const depth = depths.pop()!
      if (seen.has(f.id)) continue
      seen.add(f.id)
      const nested: Folder[] = children.get(f.id) ?? []
      if (depth >= 0) rows.push({ folder: f, depth: depth, branch: nested.length > 0 })
      // 逆序入栈使第一个子目录先显示。
      const next = depth < 0 || collapsed.includes(f.id) ? -1 : depth + 1
      for (let i = nested.length - 1; i >= 0; i--) {
        stack.push(nested[i])
        depths.push(next)
      }
    }
  }
  return rows
}

// 跳转到深层目录时只打开祖先，保留其他分支的折叠状态。
export function revealFolder(folders: Folder[], collapsed: string[], id: string): string[] {
  const ancestors = new Set<string>()
  let parent = folders.find(f => f.id === id)?.parentId
  // 防止主机返回的父级链形成环。
  while (parent && !ancestors.has(parent)) {
    ancestors.add(parent)
    parent = folders.find(f => f.id === parent)?.parentId
  }
  return collapsed.filter(key => !ancestors.has(key))
}

// 显式选择优先，配置已删除时回退到主机列表首项。
export function selectProfile(profiles: Profile[], requested?: string, current?: string, startup?: string): Profile | undefined {
  const id = requested ?? current ?? startup
  return profiles.find(p => p.id === id) ?? profiles[0]
}

export interface Profile {
  id: string
  name: string
  defaultColumns: number
  defaultRows: number
}

// 页面背景只使用当前目录；空值交给系统主题，不能继承其他页面。
export function panelColor(current: Folder): string {
  const value = (current.backgroundColor ?? '').trim().toLowerCase()
  if (value === 'transparent') return '#00000000'
  // 网页色值的透明度在末尾，ArkUI 使用前置透明度。
  if (/^#[a-f\d]{3,4}$/.test(value) || /^#[a-f\d]{6}([a-f\d]{2})?$/.test(value)) {
    const hex = value.length < 6 ? value.slice(1).split('').map(c => c + c).join('') : value.slice(1)
    return '#' + hex.slice(6) + hex.slice(0, 6)
  }
  // 兼容主机颜色选择器输出的整数、百分比通道和小数透明度。
  const match = /^rgba?\(([^()]+)\)$/.exec(value)
  if (!match) return ''
  const parts = match[1].trim().split(/\s*[,/]\s*|\s+/)
  if (parts.length !== 3 && parts.length !== 4) return ''
  const bytes: string[] = []
  for (let i = 0; i < parts.length; i++) {
    const part = parts[i]
    if (!/^(?:\d+\.?\d*|\.\d+)%?$/.test(part)) return ''
    const limit = part.endsWith('%') ? 100 : i === 3 ? 1 : 255
    const n = parseFloat(part)
    if (n > limit) return ''
    bytes.push(Math.round(n / limit * 255).toString(16).padStart(2, '0'))
  }
  return '#' + (bytes[3] ?? '') + bytes.slice(0, 3).join('')
}

// 只缓存最近三个页面的只读显示树，不能复用旧会话或已变更的组件配置。
interface SavedTree { widget: Widget; tree: UiNode }
export class PageCache {
  private pages: Map<string, Map<string, SavedTree>> = new Map()
  private order: string[] = []

  // 离开时保存已就绪的画面，不复制会话和手势对象。
  save(id: string, widgets: Widget[], trees: (UiNode | undefined)[]): void {
    const page = new Map<string, SavedTree>()
    widgets.forEach((widget: Widget, i: number) => {
      const tree = trees[i]
      if (tree) page.set(widget.id, { widget: widget, tree: tree })
    })
    if (!page.size) return
    this.order = this.order.filter(key => key !== id)
    this.order.push(id)
    this.pages.set(id, page)
    if (this.order.length > 3) this.pages.delete(this.order.shift()!)
  }

  // 仅位置变化时仍可复用，主机会推送最新树替换快照。
  read(id: string, widget: Widget): UiNode | undefined {
    const saved = this.pages.get(id)?.get(widget.id)
    return saved && saved.widget.type === widget.type && saved.widget.data === widget.data ? saved.tree : undefined
  }
}

// 保留原顺序并合并主机增删改，位置事件可能只携带坐标。
export function mergeWidgets(current: Widget[], incoming: Widget[], removed: string[]): Widget[] {
  const items = new Map<string, Widget>()
  current.forEach(w => { items.set(w.id, w) })
  for (const change of incoming) {
    const old = items.get(change.id)
    // 新增组件携带完整定义，保留主机提供的扩展字段。
    if (!old) {
      items.set(change.id, change)
      continue
    }
    // 局部消息未包含的字段沿用已加载数据。
    items.set(change.id, { id: change.id, type: change.type ?? old?.type ?? '',
      positionX: change.positionX ?? old?.positionX ?? 0, positionY: change.positionY ?? old?.positionY ?? 0,
      width: change.width ?? old?.width ?? 1, height: change.height ?? old?.height ?? 1,
      data: change.data ?? old?.data })
  }
  removed.forEach(id => { items.delete(id) })
  return Array.from(items.values())
}

// 移动和缩放只改变对应的视图键，保留数据会话。
export function layoutKey(widget: Widget): string {
  return [widget.id, widget.type, widget.positionX, widget.positionY, widget.width, widget.height].join(':')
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

// 主机词条可带 {name} 占位符，按官方客户端规则替换参数并支持花括号转义。
function formatTemplate(template: string, args: Record<string, Object> | undefined,
  dictionary: Record<string, string>, depth: number): string {
  // 限制嵌套解析层级，避免异常自引用阻塞界面。
  if (depth > 8) return template
  // 占位符只接受合法标识符，缺失参数保留原样以便定位主机词条问题。
  return template.replace(/\{\{|\}\}|\{([A-Za-z_][A-Za-z0-9_]*)\}/g, (match: string, name: string): string => {
    if (match === '{{') return '{'
    if (match === '}}') return '}'
    if (!args || !name) return match
    const value = args[name]
    if (value === undefined) return match
    if (typeof value === 'string') return value
    if (typeof value === 'number') return String(value)
    if (typeof value === 'boolean') return value ? 'true' : 'false'
    // 参数本身可能是嵌套本地化引用，按同一词典递归展开。
    if (typeof value === 'object' && value !== null) {
      return localize(value, dictionary, depth + 1)
    }
    return match
  })
}

// 解析 $localized 引用，按 count 支持复数词条回退，与官方 translate 保持一致。
function localize(value: Object | undefined, dictionary: Record<string, string>, depth: number): string {
  if (depth > 8) return ''
  if (typeof value === 'string') return value
  const ref = (value as Record<string, Object> | undefined)?.['$localized'] as Record<string, Object> | undefined
  if (!ref) return ''
  const scope = ref['scope']
  const key = ref['key']
  if (typeof scope !== 'string' || typeof key !== 'string') return ''
  const args = ref['arguments'] as Record<string, Object> | undefined
  const qualified = scope + ':' + key
  let template = dictionary[qualified]
  if (template === undefined && args && typeof args['count'] === 'number') {
    const plural = (args['count'] as number) === 1 ? '.One' : '.Other'
    template = dictionary[qualified + plural] ?? dictionary[qualified + '.Other']
  }
  if (template === undefined) return ''
  return formatTemplate(template, args, dictionary, depth)
}

// 纯文本直接展示，翻译引用从主机当前语言的词典解析并代入模板参数。
export function labelOf(node: UiNode, dictionary: Record<string, string>): string {
  const text = node.properties?.['text']
  if (typeof text === 'string') return text
  return localize(text, dictionary, 0)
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
