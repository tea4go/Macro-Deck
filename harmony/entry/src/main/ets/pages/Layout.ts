import type { UiNode } from './Protocol'

// 外部网格按较短可用边等比缩放，过密时保留最小触摸尺寸。
export function cellSize(width: number, height: number, cols: number, rows: number, gap: number): number {
  return Math.max(46, Math.floor(Math.min((width + gap) / cols, (height + gap) / rows) - gap))
}

// 每个绘制项保留协议节点，交互时直接按节点 ID 路由。
export interface Box { x: number; y: number; w: number; h: number }
export interface Part {
  node: UiNode
  box: Box
  unit: number
  kind: string
  disabled: boolean
  rotation: number
}
interface Length { basis: number; maxOfCell?: number; maxOfCross?: number }
interface Progress { positionMs: number; durationMs?: number; rate: number; anchor: string }

// 对外部数据做数值和类型约束，避免异常尺寸污染兄弟节点。
export function numberOf(node: UiNode, key: string, fallback: number): number {
  const v = node.properties?.[key]
  return typeof v === 'number' && Number.isFinite(v) ? v : fallback
}

// 允许换行且未指定行数时，由可用高度和字体自适应共同限制文本。
export function textLines(n: UiNode): number {
  const limit = numberOf(n, 'maxLines', 0)
  if (limit > 0) return Math.max(1, Math.floor(limit))
  return n.properties?.['wrap'] === true ? 100 : 1
}

export function word(node: UiNode, key: string, fallback: string = ''): string {
  const v = node.properties?.[key]
  return typeof v === 'string' ? v : fallback
}

export function lengthOf(node: UiNode, key: string, unit: number, fallback: number): number {
  const v = node.properties?.[key] as Length | undefined
  if (!v || !Number.isFinite(v.basis)) return fallback
  return Math.max(0, Math.min(v.basis, v.maxOfCell ?? 8, v.maxOfCross ?? 8, 8) * unit)
}

// 时间由主机时间锚点推导，后台或掉帧后无需累加补偿。
export function progress(node: UiNode): Progress | undefined {
  const value = node.properties?.['value'] as Record<string, Object> | undefined
  // 运行时主机省略默认速率 1，暂停时显式下发 0。
  const raw = value?.['$progress'] as Progress | undefined
  if (!raw || !Number.isFinite(raw.positionMs)) return undefined
  return { positionMs: raw.positionMs, rate: Number.isFinite(raw.rate) ? raw.rate : 1,
    anchor: raw.anchor, durationMs: raw.durationMs && raw.durationMs > 0 ? raw.durationMs : undefined }
}

export function elapsed(p: Progress, now: number): number {
  const anchor = Date.parse(p.anchor)
  const delta = Number.isFinite(anchor) ? (now - anchor) * p.rate : 0
  return Math.max(0, Math.min(p.durationMs ?? Number.MAX_SAFE_INTEGER, p.positionMs + delta))
}

// 十二点为零度，时针随分钟、分针随秒针连续偏移。
export function handAngles(now: number): number[] {
  const d = new Date(now)
  return [d.getHours() % 12 * 30 + d.getMinutes() / 2, d.getMinutes() * 6 + d.getSeconds() / 10, d.getSeconds() * 6]
}

export function timeLabel(node: UiNode, now: number): string {
  const p = progress(node)
  const format = word(node, 'format')
  if (!p) {
    // 与电脑端一致，缺失媒体进度时不显示时间。
    if (node.type === 'macrodeck.progress-text') return ''
    // 时钟和日期使用校准后的系统时间。
    const date = new Date(now)
    // 默认日期显示月日和星期，避免系统默认的美式数字日期。
    if (format === 'date' || format === 'date-long') {
      return (date.getMonth() + 1) + '月' + date.getDate() + '日周' + '日一二三四五六'[date.getDay()]
    }
    if (format.startsWith('date')) return date.toLocaleDateString()
    return date.toTimeString().slice(0, node.properties?.['seconds'] ? 8 : 5)
  }
  const duration = p.durationMs ?? 0
  const position = elapsed(p, now)
  const ms = format === 'remaining' ? duration - position : format === 'duration' ? duration : position
  const seconds = Math.floor(ms / 1000)
  const minutes = Math.floor(seconds / 60)
  const head = minutes < 60 ? String(minutes) : Math.floor(minutes / 60) + ':' + String(minutes % 60).padStart(2, '0')
  return head + ':' + String(seconds % 60).padStart(2, '0')
}

// 计算堆栈子项的固有尺寸，优先使用主机指定的主轴长度。
function intrinsic(n: UiNode, unit: number, horizontal: boolean, depth: number): number {
  const size = lengthOf(n, 'size', unit, unit * 0.13)
  const fixed = lengthOf(n, 'mainSize', unit, -1)
  if (fixed >= 0) return fixed
  if (depth > 16) return 0
  if (n.type === 'ui.icon') return size
  // 数字时钟的主行与日期紧凑排列，不额外预留多行文本空间。
  if (n.type === 'macrodeck.dynamic-text' && !horizontal) return size * 1.08
  if (n.type.includes('text')) {
    return horizontal ? size * Math.max(1, word(n, 'text').length * 0.65) :
      Math.max(9, size * 1.3) * Math.min(4, numberOf(n, 'maxLines', 1))
  }
  // 包裹内容的嵌套堆栈以子项实际需求为准。
  if (n.type === 'ui.stack' && n.children?.length) {
    const same = (word(n, 'direction') === 'horizontal') === horizontal
    let used = 0
    for (const child of n.children) {
      const v = intrinsic(child, unit, horizontal, depth + 1)
      used = same ? used + v : Math.max(used, v)
    }
    return used + 2 * lengthOf(n, 'padding', unit, 0)
  }
  return unit * 0.35
}

// 原生布局选择响应式分支时沿用同一套固有尺寸估算。
export function intrinsicLength(n: UiNode, unit: number, horizontal: boolean): number {
  return intrinsic(n, unit, horizontal, 0)
}

// 递归布局后按绘制顺序输出叶子和交互区域，禁止按外层业务类型硬编码。
export function layout(root: UiNode, width: number, height: number): Part[] {
  const parts: Part[] = []
  const unit = Math.min(width, height)
  visit(root, { x: 0, y: 0, w: width, h: height }, unit, parts, false, 0, 0)
  // 让命中区域位于装饰之上，最上方保留原生可调控件的输入优先级。
  const inputs = ['ui.slider', 'ui.toggle']
  return parts.filter(p => p.kind !== 'hit' && !inputs.includes(p.kind))
    .concat(parts.filter(p => p.kind === 'hit'), parts.filter(p => inputs.includes(p.kind)))
}

// 自绘弧线避免系统仪表盘自动附加最小值、最大值和指针。
export function arc(p: Part, fraction: number): number[][] {
  const start = numberOf(p.node, 'startAngle', -135)
  const sweep = Math.min(360, Math.max(-360, numberOf(p.node, 'endAngle', 135) - start))
  const extent = sweep * Math.min(1, Math.max(0, fraction))
  const radius = Math.max(0, Math.min(p.box.w, p.box.h) - lengthOf(p.node, 'thickness', p.unit, p.unit * 0.07)) / 2
  const count = Math.max(1, Math.ceil(Math.abs(extent) / 4))
  const points: number[][] = []
  for (let i = 0; i <= count; i++) {
    const angle = (start + extent * i / count) * Math.PI / 180
    points.push([p.box.w / 2 + radius * Math.sin(angle), p.box.h / 2 - radius * Math.cos(angle)])
  }
  return points
}

function visit(n: UiNode, b: Box, u: number, out: Part[], disabled: boolean, depth: number, rotation: number): void {
  if (!n || depth > 32 || out.length >= 512 || b.w <= 0 || b.h <= 0) return
  const props = n.properties
  const modifiers = props?.['modifiers'] as Record<string, Object> | undefined
  const blocked = disabled || modifiers?.['disabled'] === true
  const angle = rotation + numberOf(n, 'rotation', 0)
  const children = n.children ?? []
  const events = props?.['events'] as string[] | undefined
  // 背景和交互层在前，子控件优先接收指针，装饰节点允许穿透。
  const kind = n.type
  if (word(n, 'background') || kind === 'ui.shape') {
    out.push({ node: n, box: b, unit: u, kind: 'surface', disabled: true, rotation: angle })
  }
  // 动作按钮的图标直接挂在容器上，占满背景并位于文字与触控层下方。
  if (kind === 'ui.button' && props?.['source']) {
    out.push({ node: n, box: b, unit: u, kind: 'ui.image', disabled: true, rotation: angle })
  }
  if (!blocked && Array.isArray(events) && events.some(e => e.includes('press') || e === 'tap')) {
    out.push({ node: n, box: b, unit: u, kind: 'hit', disabled: false, rotation: angle })
  }
  if (!children.length) {
    // 未识别的叶节点优先使用提供者给出的降级内容。
    if (kind !== 'ui.shape' && kind !== 'ui.stack' && kind !== 'ui.layer') {
      if (n.fallback && !kind.startsWith('ui.') && !kind.startsWith('macrodeck.')) {
        visit(n.fallback, b, u, out, blocked, depth + 1, angle)
      } else out.push({ node: n, box: b, unit: u, kind, disabled: blocked, rotation: angle })
    }
    return
  }
  // 统一内边距和间距，子元素坐标始终相对于卡片左上角。
  const pad = Math.min(lengthOf(n, 'padding', u, 0), Math.min(b.w, b.h) / 2)
  const box: Box = { x: b.x + pad, y: b.y + pad, w: b.w - 2 * pad, h: b.h - 2 * pad }
  const gap = lengthOf(n, 'gap', u, 0)
  if (kind === 'ui.grid') {
    const cols = Math.max(1, Math.floor(numberOf(n, 'columns', 1)))
    const rows = Math.max(1, numberOf(n, 'rows', Math.ceil(children.length / cols)))
    const dx = (box.w + gap) / cols
    const dy = (box.h + gap) / rows
    children.forEach((child, i) => visit(child, { x: box.x + i % cols * dx, y: box.y + Math.floor(i / cols) * dy,
      w: dx - gap, h: dy - gap }, u, out, blocked, depth + 1, angle))
    return
  }
  // 叠层、变换和按钮复用同一空间，响应式候选只选择一个分支。
  // 按钮内部采用与堆栈相同的排版规则。
  if (kind !== 'ui.stack' && kind !== 'ui.list' && kind !== 'ui.button') {
    const alternatives = kind === 'ui.responsive' || kind === 'ui.first-fit'
    const items = alternatives ? [children.find(c => intrinsic(c, u, false, 0) <= box.h) ?? children[children.length - 1]] : children
    for (const child of items) visit(child, box, u, out, blocked, depth + 1, angle)
    return
  }
  // 栈布局先分配固定尺寸，再分摊剩余空间，空间不足时同比压缩。
  const horizontal = word(n, 'direction') === 'horizontal'
  // 记录实际绘制项，避免依赖主机在文字外添加的容器层数。
  const firstChild = out.length
  const total = horizontal ? box.w : box.h
  const free = Math.max(0, total - gap * (children.length - 1))
  const sizes = children.map(c => c.properties?.['fill'] === true ? -1 : intrinsic(c, u, horizontal, 0))
  const flexible = sizes.filter(v => v < 0).length
  const used = sizes.reduce((sum, v) => sum + Math.max(0, v), 0)
  const ratio = used > free ? free / used : 1
  const spare = flexible ? 0 : Math.max(0, free - used)
  const justify = word(n, 'justify')
  let offset = justify === 'center' ? spare / 2 : justify === 'end' ? spare : 0
  children.forEach((c, i) => {
    const size = sizes[i] < 0 ? Math.max(0, free - used) / flexible : sizes[i] * ratio
    const child: Box = horizontal ? { x: box.x + offset, y: box.y, w: size, h: box.h } :
      { x: box.x, y: box.y + offset, w: box.w, h: size }
    visit(c, child, u, out, blocked, depth + 1, angle)
    offset += size + gap
  })
  // 单个居中标签独享按钮内容区；保留嵌套容器的水平内边距。
  if (kind === 'ui.button' && justify === 'center' && !horizontal) {
    const content = out.slice(firstChild).filter(p => p.kind !== 'surface' && p.kind !== 'hit')
    if (content.length === 1 && content[0].kind === 'ui.text' && textLines(content[0].node) > 1) {
      const label = content[0]
      label.box = { x: label.box.x, w: label.box.w, y: box.y, h: box.h }
    }
  }
}
