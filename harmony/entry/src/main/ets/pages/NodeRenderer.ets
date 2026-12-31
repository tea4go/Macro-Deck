// 仅接收已解码的图片，不在界面层保存令牌。
import { image } from '@kit.ImageKit'
import { UiNode, labelOf, imagePath } from './Protocol'
import { word, numberOf, lengthOf, textLines, progress, elapsed, timeLabel, handAngles, intrinsicLength } from './Layout'
import { SliderWidget } from './SliderWidget'

// 原生 Flex 渲染时每个协议节点对应一个可复用视图模型。
@Observed
class UiView {
  id: string
  kind: string
  node: UiNode
  unit: number = 0
  // inline 尺寸模式：auto 由内容决定，percent 占满父容器，fixed 使用主轴/交叉轴给定长度。
  widthMode: string = 'auto'
  widthValue: number = 0
  heightMode: string = 'auto'
  heightValue: number = 0
  // 主轴 fill 节点通过 layoutWeight 分摊剩余空间。
  weight: number = 0
  boundW: boolean = false
  boundH: boolean = false
  hintH: number = 0
  blocked: boolean = false
  children: UiView[] = []

  constructor(node: UiNode) {
    this.id = node.id
    this.kind = node.type
    this.node = node
  }
}

interface Place {
  mode: string
  boundW: boolean
  boundH: boolean
  hintH: number
}

interface Source { resourceId?: string; contentHash?: string }

// 资源限定在配对主机，避免加载节点指定的任意网址。
// 详情和卡片共用受限的主机资源路径。
export function resource(node: UiNode): string {
  const source = node.properties?.['source'] as Source | undefined
  return imagePath(source?.resourceId ?? '', source?.contentHash ?? '')
}

// 保留主机显式颜色，未指定颜色时按系统主题选取语义色。
function color(n: UiNode, key: string, fallback: ResourceColor): ResourceColor {
  const value = word(n, key)
  return /^#([\da-f]{6}|[\da-f]{8})$/i.test(value) ? value : fallback
}

// 仅接受协议中的十六进制颜色，用于渐变与区间条绘制。
function hexColor(n: UiNode, key: string): string {
  const value = word(n, key)
  return /^#([\da-f]{6}|[\da-f]{8})$/i.test(value) ? value : ''
}

function ink(node: UiNode): ResourceColor {
  const role = word(node, 'role')
  return color(node, 'color', role === 'muted' ? $r('app.color.hint') :
    role === 'secondary' ? $r('app.color.secondary_text') : $r('app.color.primary_text'))
}

// 使用系统可显示的简洁符号，常用播放与暂停图标由基本图形绘制。
function symbol(n: UiNode): string {
  const icons: Record<string, string> = { 'plus': '+', 'minus': '−', 'check': '✓', 'clock': '◷',
    'arrow-left': '←', 'arrow-right': '→', 'arrow-up': '↑', 'arrow-down': '↓', 'refresh': '↻',
    'settings': '⚙', 'heart': '♡', 'star': '☆', 'power': '⏻', 'sun': '☀', 'moon': '☾',
    'volume-2': '◖))', 'music-note': '♫', 'folder': '▱', 'x': '×', 'info': 'ⓘ', 'zap': 'ϟ' }
  return icons[word(n, 'icon')] ?? '◇'
}

// 文本和容器由内容决定主轴尺寸，其余叶子沿用协议固有尺寸估算。
function isNatural(node: UiNode): boolean {
  const kind = node.type
  if (kind === 'ui.text' || kind === 'macrodeck.progress-text' || kind === 'macrodeck.dynamic-text') return true
  if (kind === 'ui.stack' || kind === 'ui.list' || kind === 'ui.button' || kind === 'ui.grid' ||
    kind === 'ui.layer' || kind === 'ui.responsive' || kind === 'ui.first-fit' || kind === 'ui.transform') return true
  return (node.children?.length ?? 0) > 0
}

function defaultExtent(node: UiNode, unit: number): number {
  // 图片与图标的固有主轴尺寸取协议 size，避免默认交叉尺寸撑高行高。
  if (node.type === 'ui.icon' || node.type === 'ui.image') return Math.max(1, lengthOf(node, 'size', unit, unit * 0.13))
  return Math.max(1, unit * 0.35)
}

// 图表统一以卡片内的局部坐标绘制，忽略非法采样。
// plotTop 是顶部预留比例，与官方 chartPaths 一致：数据只映射到底部 (1 - plotTop) 区域。
function chartPoints(node: UiNode, w: number, h: number): number[][] {
  const data = node.properties?.['points'] as number[] | undefined
  if (!Array.isArray(data)) return []
  // 采样值按协议夹紧到 0..1，单点数据画成横贯宽度的水平线。
  const values = data.filter(v => typeof v === 'number' && Number.isFinite(v))
    .map(v => Math.min(1, Math.max(0, v)))
  if (values.length === 0) return []
  const top = Math.min(1, Math.max(0, numberOf(node, 'plotTop', 0))) * h
  const y = (value: number): number => h - value * (h - top)
  if (values.length === 1) return [[0, y(values[0])], [w, y(values[0])]]
  return values.map((v, i) => [i / (values.length - 1) * w, y(v)])
}

// 面积路径沿折线向下闭合到底边，对应官方 widget-chart-area 的浅色填充。
function chartArea(node: UiNode, w: number, h: number): number[][] {
  const line = chartPoints(node, w, h)
  if (line.length === 0) return []
  return [[0, h], ...line, [w, h]]
}

// 自绘弧线避免系统仪表盘自动附加最小值、最大值和指针，尺寸由实测盒子提供。
function arcPoints(node: UiNode, unit: number, w: number, h: number, fraction: number): number[][] {
  const start = numberOf(node, 'startAngle', -135)
  const sweep = Math.min(360, Math.max(-360, numberOf(node, 'endAngle', 135) - start))
  const extent = sweep * Math.min(1, Math.max(0, fraction))
  const radius = Math.max(0, Math.min(w, h) - lengthOf(node, 'thickness', unit, unit * 0.07)) / 2
  const count = Math.max(1, Math.ceil(Math.abs(extent) / 4))
  const points: number[][] = []
  for (let i = 0; i <= count; i++) {
    const angle = (start + extent * i / count) * Math.PI / 180
    points.push([w / 2 + radius * Math.sin(angle), h / 2 - radius * Math.cos(angle)])
  }
  return points
}

// 图片节点独立持有异步状态，路径变化时丢弃旧请求结果。
@Component
export struct BitmapImage {
  @Prop @Watch('reload') path: string = ''
  @Prop fit: boolean = false
  loadImage?: (path: string) => Promise<image.PixelMap>
  @State private bitmap?: image.PixelMap = undefined
  private current: string = ''

  aboutToAppear(): void { this.reload() }

  private reload(): void {
    if (this.path === this.current) return
    this.current = this.path
    this.bitmap = undefined
    if (!this.path || !this.loadImage) return
    const path = this.path
    this.loadImage(path).then((map: image.PixelMap) => {
      // 同一路径的旧结果允许复用，过期请求立即释放像素内存。
      if (this.current === path) this.bitmap = map
      else map.release()
    }).catch(() => {
      // 加载失败时保留按钮文字，下次布局更新可重试。
      if (this.current === path) this.current = ''
    })
  }

  aboutToDisappear(): void { this.current = '' }

  build() {
    Image(this.bitmap).width('100%').height('100%')
      .objectFit(this.fit ? ImageFit.Cover : ImageFit.Contain)
  }
}

// 单个协议节点映射为 ArkUI 原生布局组件，尺寸由 Flex 根据真实内容测量。
@Component
struct UiNodeView {
  @ObjectLink @Watch('changed') model: UiView
  loadImage?: (path: string) => Promise<image.PixelMap>
  dictionary: Record<string, string> = {}
  clockOffset: number = 0
  send: (node: string, name: string, value?: number | boolean) => void = () => {}
  lock: (active: boolean) => void = () => {}
  @State private now: number = Date.now()
  @State private down: boolean = false
  // 记录原生布局测量出的盒子，供圆环、表盘和图标按实际尺寸绘制。
  @State private bw: number = 0
  @State private bh: number = 0
  private timer: number = -1
  private single: number = -1
  // 触摸判定字段：长按定时器、按下坐标与移动标记。
  private hold: number = -1
  private touchX: number = 0
  private touchY: number = 0
  private moved: boolean = false
  private longFired: boolean = false

  aboutToAppear(): void { this.changed() }

  private changed(): void {
    // 轮询时间只服务运行中的计时节点，静态卡片不启动定时器。
    clearInterval(this.timer)
    this.now = Date.now() + this.clockOffset
    const node = this.model.node
    const ref = progress(node)
    if (node.type === 'macrodeck.dynamic-text' || node.type === 'macrodeck.clock-dial') {
      this.timer = setInterval(() => { this.now = Date.now() + this.clockOffset }, 1000)
    } else if (ref && ref.rate !== 0) {
      this.timer = setInterval(() => { this.now = Date.now() + this.clockOffset }, 150)
    }
  }

  aboutToDisappear(): void {
    // 节点销毁后不派发延迟单击或后台刷新。
    clearInterval(this.timer)
    clearTimeout(this.single)
    clearTimeout(this.hold)
  }

  private interactive(): boolean {
    // 祖先禁用区域内的节点不接收任何点击或按键。
    if (this.model.blocked) return false
    const events = this.model.node.properties?.['events'] as string[] | undefined
    return Array.isArray(events) && events.some((e: string) => e.includes('press') || e === 'tap')
  }

  private activate(): void {
    // 只有声明双击的控件才延迟单击，其余按键直接响应。
    const n = this.model.node
    const events = n.properties?.['events'] as string[]
    const name = events.includes('press') ? 'press' : 'tap'
    if (!events.includes('double-press')) { this.send(n.id, name); return }
    if (this.single !== -1) {
      clearTimeout(this.single)
      this.single = -1
      this.send(n.id, 'double-press')
    } else {
      this.single = setTimeout(() => { this.single = -1; this.send(n.id, name) }, 260)
    }
  }

  // 滚动容器内的系统点击与手势未能触发，改为基于触摸事件自行判定按下、长按和单击。
  private touchDown(x: number, y: number): void {
    this.down = true
    this.moved = false
    this.longFired = false
    this.touchX = x
    this.touchY = y
    this.send(this.model.node.id, 'press-start')
    clearTimeout(this.hold)
    this.hold = setTimeout(() => {
      this.hold = -1
      if (!this.down || this.moved) return
      this.longFired = true
      const events = this.model.node.properties?.['events'] as string[]
      if (events.includes('long-press')) this.send(this.model.node.id, 'long-press')
    }, 500)
  }

  private touchMove(x: number, y: number): void {
    // 手指移动超过阈值视为拖动或滚动，不再触发点击和长按。
    if (!this.down || this.moved) return
    if (Math.abs(x - this.touchX) > 10 || Math.abs(y - this.touchY) > 10) {
      this.moved = true
      clearTimeout(this.hold)
      this.hold = -1
    }
  }

  private touchUp(cancel: boolean): void {
    clearTimeout(this.hold)
    this.hold = -1
    if (!this.down) return
    this.down = false
    this.send(this.model.node.id, 'press-end')
    if (!cancel && !this.moved && !this.longFired) this.activate()
  }

  private widthRule(): Length {
    if (this.model.widthMode === 'fixed') return this.model.widthValue
    if (this.model.widthMode === 'percent') return '100%'
    return 'auto'
  }

  private heightRule(): Length {
    if (this.model.heightMode === 'fixed') return this.model.heightValue
    if (this.model.heightMode === 'percent') return '100%'
    return 'auto'
  }

  private contentWidth(): Length { return this.model.boundW ? '100%' : 'auto' }
  private contentHeight(): Length { return this.model.boundH ? '100%' : 'auto' }

  // 方法名避开自定义组件自带的 background 属性，防止与系统链式属性冲突。
  private surfaceColor(): ResourceColor {
    const n = this.model.node
    if (this.model.kind === 'ui.shape') return color(n, 'background', color(n, 'color', Color.Transparent))
    // 主机省略动作按钮底色时沿用电脑端的默认强调色，显式背景仍优先。
    if (n.type === 'ui.button' && n.id === 'actionButton') return color(n, 'background', '#2196F3')
    return color(n, 'background', Color.Transparent)
  }

  private cornerRadius(): number {
    const n = this.model.node
    if (word(n, 'shape') === 'circle') return this.model.unit / 2
    return lengthOf(n, 'cornerRadius', this.model.unit, 0)
  }

  private paddingPx(): number {
    return Math.min(lengthOf(this.model.node, 'padding', this.model.unit, 0), this.model.unit / 2)
  }

  private gapPx(): number {
    return lengthOf(this.model.node, 'gap', this.model.unit, 0)
  }

  private justify(): FlexAlign {
    const value = word(this.model.node, 'justify')
    return value === 'center' ? FlexAlign.Center : value === 'end' ? FlexAlign.End :
      value === 'space-between' ? FlexAlign.SpaceBetween : FlexAlign.Start
  }

  private displayText(): string {
    const n = this.model.node
    if (this.model.kind === 'macrodeck.progress-text' || this.model.kind === 'macrodeck.dynamic-text') {
      return timeLabel(n, this.now)
    }
    return labelOf(n, this.dictionary) || word(n, 'label')
  }

  private maxFontPx(): number {
    const u = this.model.unit
    return Math.max(7, lengthOf(this.model.node, 'size', u, u * 0.13))
  }

  private minFontPx(): number {
    const u = this.model.unit
    return Math.max(5, lengthOf(this.model.node, 'minSize', u, u * 0.055))
  }

  private fraction(): number {
    // 进度条既可为主机固定值，也可随时间锚点推进。
    const n = this.model.node
    const ref = progress(n)
    return ref?.durationMs ? elapsed(ref, this.now) / ref.durationMs : numberOf(n, 'level', numberOf(n, 'end', 0))
  }

  private iconSize(): number {
    const u = this.model.unit
    return Math.max(1, lengthOf(this.model.node, 'size', u, u * 0.13))
  }

  private iconExtent(): number {
    const icon = word(this.model.node, 'icon')
    if (icon === 'pause' || icon === 'play') {
      // 播放与暂停沿用原实现的盒高基准，尚未测量时退回图标尺寸。
      return this.bh > 0 ? this.bh : this.iconSize()
    }
    const h = this.bh > 0 ? this.bh : this.iconSize()
    const w = this.bw > 0 ? this.bw : this.iconSize()
    return Math.min(h, w)
  }

  private clockDiameter(): number {
    return Math.min(this.bw, this.bh)
  }

  private needsMeasure(): boolean {
    // 只有依赖实际盒子的绘制类型才同步测量结果，避免整棵节点树反复重绘。
    const kind = this.model.kind
    if (kind === 'ui.gauge' || kind === 'ui.dial' || kind === 'ui.chart' || kind === 'ui.icon' ||
      kind === 'macrodeck.clock-dial' || kind === 'ui.range-bar') return true
    return kind === 'macrodeck.dynamic-text' && word(this.model.node, 'format').startsWith('time')
  }

  private digitalFontSize(): number {
    // 数字时钟按原公式同时受卡片短边与实测宽度约束。
    const cap = this.model.unit * 0.24
    if (this.bw <= 0) return cap
    return Math.min(cap, this.bw / (this.model.node.properties?.['seconds'] ? 3.52 : 2.85))
  }

  private columnsTemplate(): string {
    const cols = Math.max(1, Math.floor(numberOf(this.model.node, 'columns', 1)))
    let text = ''
    for (let i = 0; i < cols; i++) text += (i > 0 ? ' ' : '') + '1fr'
    return text
  }

  private rowsTemplate(): string {
    const cols = Math.max(1, Math.floor(numberOf(this.model.node, 'columns', 1)))
    const count = Math.max(1, this.model.children.length)
    const rows = Math.max(1, Math.floor(numberOf(this.model.node, 'rows', Math.ceil(count / cols))))
    let text = ''
    for (let i = 0; i < rows; i++) text += (i > 0 ? ' ' : '') + '1fr'
    return text
  }

  @Builder
  childList() {
    ForEach(this.model.children, (child: UiView) => {
      renderUiNode(child, this.loadImage, this.dictionary, this.clockOffset, this.send, this.lock)
    }, (child: UiView) => child.id + ':' + child.kind)
  }

  @Builder
  pressTint() {
    Stack() {}
      .width('100%').height('100%')
      .backgroundColor('#240080FF')
      .hitTestBehavior(HitTestMode.None)
  }

  // 刻度和指针共用中心旋转，尺寸按实测表盘短边计算。
  @Builder
  clockLine(d: number, angle: number, from: number, to: number, width: number, tint: ResourceColor) {
    Line().width(d).height(d).startPoint([d / 2, d * (0.5 - from)]).endPoint([d / 2, d * (0.5 - to)])
      .stroke(tint).strokeWidth(d * width).strokeLineCap(LineCapStyle.Round)
      .rotate({ angle: angle < 0 ? handAngles(this.now)[-angle - 1] : angle })
  }

  @Builder
  clockFace(d: number) {
    Stack() {
      Stack().width(d * 0.96).height(d * 0.96).borderRadius(d * 0.48).backgroundColor('#0B808080')
      ForEach([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11], (i: number) => {
        this.clockLine(d, i * 30, i % 3 === 0 ? 0.37 : 0.405, 0.44, i % 3 === 0 ? 0.025 : 0.015,
          i % 3 === 0 ? $r('app.color.secondary_text') : '#999999')
      })
      this.clockLine(d, -1, -0.05, 0.21, 0.04, ink(this.model.node))
      this.clockLine(d, -2, -0.05, 0.33, 0.025, ink(this.model.node))
      if (this.model.node.properties?.['seconds'] === true) {
        this.clockLine(d, -3, -0.08, 0.37, 0.0125, $r('app.color.accent'))
      }
      Stack().width(d * 0.052).height(d * 0.052).borderRadius(d * 0.026).backgroundColor($r('app.color.accent'))
    }.width(d).height(d)
  }

  // 秒数与时分基线对齐，窄卡片为八个字符共同预留宽度。
  @Builder
  clockContent() {
    if (this.clockDiameter() > 0) {
      this.clockFace(this.clockDiameter())
    }
  }

  // 每个文本片段独立订阅时间变化，字宽由卡片实测宽度推导。
  @Builder
  digitalClockContent() {
    Text() {
      Span(timeLabel(this.model.node, this.now).slice(0, 5))
      Span(timeLabel(this.model.node, this.now).slice(5)).fontSize(this.digitalFontSize() * 0.55).fontColor('#999999')
    }
    .fontSize(this.digitalFontSize()).fontWeight(FontWeight.Bold).fontColor(ink(this.model.node)).maxLines(1)
  }

  // 横向堆栈的交叉轴对齐沿用协议 align，默认按中心对齐内容。
  private rowAlign(): VerticalAlign {
    const value = word(this.model.node, 'align')
    return value === 'start' ? VerticalAlign.Top : value === 'end' ? VerticalAlign.Bottom : VerticalAlign.Center
  }

  // 纵向堆栈未声明 align 时按 stretch 处理，子项宽度由父容器约束占满。
  private columnAlign(): HorizontalAlign {
    const value = word(this.model.node, 'align')
    return value === 'center' ? HorizontalAlign.Center : value === 'end' ? HorizontalAlign.End : HorizontalAlign.Start
  }

  @Builder
  stackLayout() {
    if (word(this.model.node, 'direction') === 'horizontal') {
      Row({ space: this.gapPx() }) {
        this.childList()
      }
      .width(this.contentWidth()).height(this.contentHeight())
      .padding(this.paddingPx()).justifyContent(this.justify())
      .alignItems(this.rowAlign())
    } else {
      Column({ space: this.gapPx() }) {
        this.childList()
      }
      .width(this.contentWidth()).height(this.contentHeight())
      .padding(this.paddingPx()).justifyContent(this.justify())
      .alignItems(this.columnAlign())
    }
  }

  // 按钮背景图位于内容下方，文字与触控仍由内部布局决定。
  @Builder
  artworkContent() {
    Stack({ alignContent: Alignment.TopStart }) {
      BitmapImage({ path: resource(this.model.node), fit: word(this.model.node, 'fit') === 'cover',
        loadImage: this.loadImage })
        .width('100%').height('100%')
      this.stackLayout()
    }
    .width(this.contentWidth()).height(this.contentHeight())
  }

  @Builder
  gridLayout() {
    Grid() {
      ForEach(this.model.children, (child: UiView) => {
        GridItem() {
          renderUiNode(child, this.loadImage, this.dictionary, this.clockOffset, this.send, this.lock)
        }.width('100%').height('100%')
      }, (child: UiView) => child.id + ':' + child.kind)
    }
    .columnsTemplate(this.columnsTemplate()).rowsTemplate(this.rowsTemplate())
    .columnsGap(this.gapPx()).rowsGap(this.gapPx())
    .width(this.contentWidth()).height(this.contentHeight())
    .padding(this.paddingPx())
  }

  @Builder
  overlayLayout() {
    Stack({ alignContent: Alignment.TopStart }) {
      this.childList()
    }
    .width(this.contentWidth()).height(this.contentHeight())
    .padding(this.paddingPx())
  }

  @Builder
  gaugeContent() {
    if (this.bw > 0 && this.bh > 0) {
      Stack() {
        Polyline().width('100%').height('100%')
          .points(arcPoints(this.model.node, this.model.unit, this.bw, this.bh, 1)).fill(Color.Transparent)
          .stroke(color(this.model.node, 'trackColor', '#16808080')).strokeLineCap(LineCapStyle.Round)
          .strokeWidth(lengthOf(this.model.node, 'thickness', this.model.unit, this.model.unit * 0.07))
        if (this.fraction() > 0) {
          Polyline().width('100%').height('100%')
            .points(arcPoints(this.model.node, this.model.unit, this.bw, this.bh, this.fraction())).fill(Color.Transparent)
            .stroke(color(this.model.node, 'levelColor', $r('app.color.accent'))).strokeLineCap(LineCapStyle.Round)
            .strokeWidth(lengthOf(this.model.node, 'thickness', this.model.unit, this.model.unit * 0.07))
        }
      }.width(this.bw).height(this.bh)
    }
  }

  @Builder
  chartContent() {
    if (this.bw > 0 && this.bh > 0) {
      // 先画折线下方的面积填充（16% 不透明度），再叠加 90% 不透明度的折线，与官方样式一致。
      Stack() {
        Polygon().width(this.bw).height(this.bh)
          .points(chartArea(this.model.node, this.bw, this.bh))
          .fill(color(this.model.node, 'color', $r('app.color.accent')))
          .fillOpacity(0.16)
        Polyline().width(this.bw).height(this.bh).points(chartPoints(this.model.node, this.bw, this.bh))
          .fill(Color.Transparent)
          .stroke(color(this.model.node, 'color', $r('app.color.accent')))
          .strokeWidth(Math.max(1, lengthOf(this.model.node, 'thickness', this.model.unit, 2)))
          .strokeLineCap(LineCapStyle.Round)
          .opacity(0.9)
      }.width(this.bw).height(this.bh)
    }
  }

  // 区间条按协议 start/end 画渐变填充，并在 marker 位置叠加圆点。
  @Builder
  rangeBarContent() {
    if (this.bw > 0 && this.bh > 0) {
      Stack({ alignContent: Alignment.TopStart }) {
        Stack({ alignContent: Alignment.TopStart }) {
          if (this.rangeStart() < this.rangeEnd()) {
            Row()
              .width((this.rangeEnd() - this.rangeStart()) * this.bw)
              .height(this.rangeThickness())
              .borderRadius(this.rangeThickness() / 2)
              .linearGradient({
                direction: GradientDirection.Right,
                colors: this.rangeGradient()
              })
              .position({ x: this.rangeStart() * this.bw, y: 0 })
          }
        }
        .width(this.bw).height(this.rangeThickness())
        .backgroundColor('#EBEBEB')
        .borderRadius(this.rangeThickness() / 2)
        .clip(true)
        .position({ x: 0, y: (this.bh - this.rangeThickness()) / 2 })
        if (this.model.node.properties?.['marker'] !== undefined && hexColor(this.model.node, 'endColor') !== '') {
          Row()
            .width(this.markerDiameter()).height(this.markerDiameter())
            .backgroundColor($r('app.color.primary_text'))
            .border({ width: this.rangeThickness() * 0.28, color: $r('app.color.surface') })
            .borderRadius(this.markerDiameter() / 2)
            .position({ x: this.markerLeft(), y: this.bh / 2 - this.markerDiameter() / 2 })
        }
      }.width(this.bw).height(this.bh)
    }
  }

  private rangeClamp(key: string, fallback: number): number {
    return Math.min(1, Math.max(0, numberOf(this.model.node, key, fallback)))
  }

  private rangeStart(): number { return this.rangeClamp('start', 0) }

  private rangeEnd(): number { return this.rangeClamp('end', 1) }

  private rangeThickness(): number {
    return Math.max(1, lengthOf(this.model.node, 'thickness', this.model.unit, this.model.unit * 0.03))
  }

  private markerDiameter(): number {
    const thickness = this.rangeThickness()
    return Math.max(0, 1.5 * thickness - 0.28 * thickness)
  }

  private markerLeft(): number {
    const thickness = this.rangeThickness()
    const inset = 0.75 * thickness + 0.14 * thickness
    if (this.bw < 2 * inset) return this.bw / 2
    const marker = this.rangeClamp('marker', 0)
    return Math.min(Math.max(marker * this.bw, inset), this.bw - inset)
  }

  private rangeGradient(): Array<[ResourceColor, number]> {
    const start = hexColor(this.model.node, 'startColor')
    const end = hexColor(this.model.node, 'endColor')
    if (start !== '' && end !== '') return [[start, 0], [end, 1]]
    return [[color(this.model.node, 'levelColor', $r('app.color.accent')), 0],
      [color(this.model.node, 'levelColor', $r('app.color.accent')), 1]]
  }

  @Builder
  progressContent() {
    // 电脑端未加载媒体时只绘制轨道，避免系统进度组件自动显示数值。
    Stack({ alignContent: Alignment.Start }) {
      Row().height('100%').width(Math.max(0, Math.min(1, this.fraction())) * 100 + '%')
        .backgroundColor(color(this.model.node, 'levelColor', $r('app.color.accent')))
    }.width('100%').height('100%').backgroundColor(color(this.model.node, 'trackColor', '#16808080')).borderRadius(20).clip(true)
  }

  @Builder
  iconContent() {
    // 电池表盘的设备图标使用 24 单位画布，描边和圆点跟随主机角色色。
    if (word(this.model.node, 'icon') === 'device-phone') {
      Stack() {
        // 边框包含描边宽度，外沿对应画布横向 4 到 20、纵向 1 到 23。
        Stack() {}
          .width(this.iconExtent() * 16 / 24).height(this.iconExtent() * 22 / 24)
          .border({ width: this.iconExtent() / 12, color: ink(this.model.node), radius: this.iconExtent() / 8 })
        // 底部圆点与手机轮廓保持相同线宽。
        Stack().width(this.iconExtent() / 12).height(this.iconExtent() / 12)
          .borderRadius(this.iconExtent() / 24).backgroundColor(ink(this.model.node)).translate({ y: this.iconExtent() / 4 })
      }.width(this.iconExtent()).height(this.iconExtent())
    } else if (word(this.model.node, 'icon') === 'pause') {
      Row({ space: this.iconExtent() * 0.22 }) {
        Rect().width(this.iconExtent() * 0.16).height(this.iconExtent() * 0.8).fill(ink(this.model.node))
        Rect().width(this.iconExtent() * 0.16).height(this.iconExtent() * 0.8).fill(ink(this.model.node))
      }
    } else if (word(this.model.node, 'icon') === 'play') {
      Polygon().width(this.iconExtent()).height(this.iconExtent())
        .points([[1, 1], [this.iconExtent() - 1, this.iconExtent() / 2], [1, this.iconExtent() - 1]])
        .stroke(ink(this.model.node)).fill(Color.Transparent).strokeWidth(1)
    } else {
      Text(symbol(this.model.node)).fontSize(this.iconExtent()).fontColor(ink(this.model.node))
    }
  }

  @Builder
  textLeaf() {
    // 标题、说明和计时文字各自使用主机下发的字体比例与字重。
    Text(this.displayText())
      .width(this.contentWidth()).height(this.contentHeight())
      .fontColor(ink(this.model.node))
      .maxFontSize(this.maxFontPx())
      .minFontSize(this.minFontPx())
      .fontWeight(word(this.model.node, 'weight') === 'bold' ? FontWeight.Bold :
        word(this.model.node, 'weight') === 'semibold' ? FontWeight.Medium : FontWeight.Normal)
      // 行高与字号一致，使文本盒高度等于协议字号，避免小卡片内多段文本溢出。
      .lineHeight(this.maxFontPx())
      .textAlign(word(this.model.node, 'align') === 'center' ? TextAlign.Center :
        word(this.model.node, 'align') === 'end' ? TextAlign.End : TextAlign.Start)
      // 先按主机允许的行数排版，空间不足时再缩放并省略。
      .maxLines(textLines(this.model.node)).textOverflow({ overflow: TextOverflow.Ellipsis })
  }

  @Builder
  content() {
    // 日历未接入时沿用主机词条，按电脑端布局放在面板顶部。
    if (this.model.kind === 'ui.text' && this.model.node.id.endsWith('.noCalendars')) {
      Text(this.displayText()).width('100%').height('100%').textAlign(TextAlign.Center).align(Alignment.Top)
        .fontSize(Math.min(14, this.model.unit * 0.10)).fontColor(ink(this.model.node))
    } else if (this.model.kind === 'ui.image' && this.model.node.id.endsWith('.coverPlaceholder')) {
      // 空封面用灰色音符，真实专辑图片仍按主机资源加载。
      Text('♫').fontColor('#A5A5AC').fontSize(this.model.unit * 0.38).textAlign(TextAlign.Center)
    } else if (this.model.kind === 'ui.button' && this.model.node.properties?.['source']) {
      this.artworkContent()
    } else if (this.model.kind === 'ui.stack' || this.model.kind === 'ui.list' || this.model.kind === 'ui.button') {
      this.stackLayout()
    } else if (this.model.kind === 'ui.grid') {
      this.gridLayout()
    } else if (this.model.children.length > 0) {
      this.overlayLayout()
    } else if (this.model.kind === 'ui.toggle') {
      Toggle({ type: ToggleType.Switch, isOn: this.model.node.properties?.['on'] === true })
        .enabled(!this.model.blocked)
        .onChange((v: boolean) => this.send(this.model.node.id, 'change', v))
    } else if (this.model.kind === 'ui.slider') {
      SliderWidget({ level: numberOf(this.model.node, 'level', 0),
        accent: color(this.model.node, 'levelColor', $r('app.color.accent')),
        vertical: word(this.model.node, 'direction') === 'vertical',
        step: Math.max(0.001, numberOf(this.model.node, 'step', 0.01)),
        trackSize: Math.max(4, Math.min(13, lengthOf(this.model.node, 'thickness', this.model.unit, 6))),
        lock: this.lock, send: (name: string, value: number) => this.send(this.model.node.id, name, value) })
    } else if (this.model.kind === 'macrodeck.clock-dial') {
      this.clockContent()
    } else if (this.model.kind === 'macrodeck.dynamic-text' && word(this.model.node, 'format').startsWith('time')) {
      this.digitalClockContent()
    } else if (this.model.kind === 'ui.gauge' || this.model.kind === 'ui.dial') {
      this.gaugeContent()
    } else if (this.model.kind === 'ui.chart') {
      this.chartContent()
    } else if (this.model.kind === 'ui.range-bar') {
      this.rangeBarContent()
    } else if (this.model.kind === 'macrodeck.progress-bar') {
      this.progressContent()
    } else if (this.model.kind === 'ui.image') {
      BitmapImage({ path: resource(this.model.node), fit: word(this.model.node, 'fit') === 'cover',
        loadImage: this.loadImage })
    } else if (this.model.kind === 'ui.icon') {
      this.iconContent()
    } else {
      this.textLeaf()
    }
  }

  build() {
    Stack() {
      this.content()
      if (this.interactive() && this.down) { this.pressTint() }
    }
    .width(this.widthRule())
    .height(this.heightRule())
    .layoutWeight(this.model.weight)
    .backgroundColor(this.surfaceColor())
    .borderRadius(this.cornerRadius())
    .rotate({ angle: numberOf(this.model.node, 'rotation', 0) })
    .opacity(numberOf(this.model.node, 'opacity', 1))
    .focusable(this.interactive())
    // 交互直接挂在根容器：内容（文字、行、列）会挡住下层兄弟，透明命中层放在下面收不到点击。
    .hitTestBehavior(HitTestMode.Default)
    .onKeyEvent(e => {
      if (!this.interactive() || e.type !== KeyType.Up || (e.keyCode !== 2054 && e.keyCode !== 2050)) return false
      this.activate()
      return true
    })
    .onTouch(e => {
      if (!this.interactive()) return
      if (e.type === TouchType.Down) {
        const t = e.touches[0]
        this.touchDown(t ? t.windowX : 0, t ? t.windowY : 0)
      } else if (e.type === TouchType.Move) {
        const t = e.touches[0]
        if (t) this.touchMove(t.windowX, t.windowY)
      } else if (e.type === TouchType.Up) {
        this.touchUp(false)
      } else if (e.type === TouchType.Cancel) {
        this.touchUp(true)
      }
    })
    .onAreaChange((_, area) => {
      // 仅在依赖实测盒子的节点同步尺寸，避免布局回调触发无效重绘。
      if (!this.needsMeasure()) return
      const w = Number(area.width)
      const h = Number(area.height)
      if (Math.abs(w - this.bw) > 0.5) this.bw = w
      if (Math.abs(h - this.bh) > 0.5) this.bh = h
    })
  }
}

// 子节点递归入口使用全局构建函数，组件实例按节点 ID 复用保留手势和计时状态。
@Builder
function renderUiNode(model: UiView, loadImage: ((path: string) => Promise<image.PixelMap>) | undefined,
  dictionary: Record<string, string>, clockOffset: number,
  send: (node: string, name: string, value?: number | boolean) => void, lock: (active: boolean) => void) {
  UiNodeView({ model: model, loadImage: loadImage, dictionary: dictionary, clockOffset: clockOffset,
    send: send, lock: lock })
}

@Component
export struct NodeRenderer {
  @Prop @Watch('reflow') tree: UiNode
  // 将宿主的图片加载能力传递到绘制层。
  loadImage?: (path: string) => Promise<image.PixelMap>
  dictionary: Record<string, string> = {}
  clockOffset: number = 0
  send: (node: string, name: string, value?: number | boolean) => void = () => {}
  lock: (active: boolean) => void = () => {}
  @State private root?: UiView = undefined
  private w: number = 0
  private h: number = 0
  // 保留上一轮视图模型，按节点 ID 复用实例以维持滑块和手势状态。
  private cache: Map<string, UiView> = new Map()

  private reflow(): void {
    // 等待测量出卡片尺寸后才能把协议单位换算为原生尺寸。
    if (!this.w || !this.h || !this.tree) return
    const old = this.cache
    const next = new Map<string, UiView>()
    const place: Place = { mode: 'root', boundW: true, boundH: true, hintH: this.h }
    const view = this.merge(old, next, this.tree, Math.min(this.w, this.h), place, false)
    this.cache = next
    this.root = view
  }

  private applySizing(view: UiView, node: UiNode, unit: number, place: Place): void {
    // 依据父容器方向把协议主轴长度转换为原生固定值、百分比或内容自适应。
    const main = lengthOf(node, 'mainSize', unit, -1)
    const fill = node.properties?.['fill'] === true
    const natural = isNatural(node)
    let wMode = 'auto'
    let wValue = 0
    let hMode = 'auto'
    let hValue = 0
    let weight = 0
    let boundW = false
    let boundH = false
    let hintH = 0
    if (place.mode === 'root' || place.mode === 'grid') {
      wMode = 'percent'
      boundW = true
      hMode = 'percent'
      boundH = true
      hintH = place.hintH
    } else if (place.mode === 'overlay') {
      wMode = place.boundW ? 'percent' : 'auto'
      boundW = place.boundW
      hMode = place.boundH ? 'percent' : 'auto'
      boundH = place.boundH
      hintH = place.hintH
    } else if (place.mode === 'h') {
      if (main >= 0) {
        wMode = 'fixed'
        wValue = main
        boundW = true
      } else if (fill) {
        weight = 1
        boundW = true
      } else if (!natural) {
        wMode = 'fixed'
        wValue = defaultExtent(node, unit)
        boundW = true
      }
      if (place.boundH) {
        hMode = 'percent'
        boundH = true
      } else if (!natural) {
        // 横向容器未限定高度时，非文本叶子使用估算交叉尺寸防止内容塌陷。
        hMode = 'fixed'
        hValue = defaultExtent(node, unit)
        boundH = true
      }
      hintH = place.hintH
    } else {
      if (place.boundW) {
        wMode = 'percent'
        boundW = true
      } else if (!natural) {
        wMode = 'fixed'
        wValue = defaultExtent(node, unit)
        boundW = true
      }
      if (main >= 0) {
        hMode = 'fixed'
        hValue = main
        boundH = true
        hintH = main
      } else if (fill) {
        weight = 1
        boundH = true
      } else if (!natural) {
        hMode = 'fixed'
        hValue = defaultExtent(node, unit)
        boundH = true
        hintH = hValue
      }
    }
    view.unit = unit
    view.widthMode = wMode
    view.widthValue = wValue
    view.heightMode = hMode
    view.heightValue = hValue
    view.weight = weight
    view.boundW = boundW
    view.boundH = boundH
    view.hintH = hintH
  }

  private selectedChildren(node: UiNode, unit: number, hintH: number): UiNode[] {
    const children = node.children ?? []
    // 响应式分支在可用高度已知时选择首个放得下的子树，否则退回首个分支。
    if ((node.type === 'ui.responsive' || node.type === 'ui.first-fit') && children.length > 0) {
      if (hintH > 0) {
        const fit = children.find(c => intrinsicLength(c, unit, false) <= hintH)
        return [fit ?? children[children.length - 1]]
      }
      return [children[0]]
    }
    return children
  }

  private childPlace(view: UiView, node: UiNode, unit: number, place: Place): Place {
    const kind = node.type
    if (kind === 'ui.grid') {
      const cols = Math.max(1, Math.floor(numberOf(node, 'columns', 1)))
      const count = Math.max(1, (node.children ?? []).length)
      const rows = Math.max(1, Math.floor(numberOf(node, 'rows', Math.ceil(count / cols))))
      const gap = lengthOf(node, 'gap', unit, 0)
      const hint = place.hintH > 0 ? Math.max(0, (place.hintH - gap * (rows - 1)) / rows) : 0
      return { mode: 'grid', boundW: true, boundH: true, hintH: hint }
    }
    if (kind === 'ui.stack' || kind === 'ui.list' || kind === 'ui.button') {
      const horizontal = word(node, 'direction') === 'horizontal'
      return { mode: horizontal ? 'h' : 'v', boundW: view.boundW, boundH: view.boundH, hintH: place.hintH }
    }
    return { mode: 'overlay', boundW: view.boundW, boundH: view.boundH, hintH: place.hintH }
  }

  private merge(old: Map<string, UiView>, next: Map<string, UiView>, node: UiNode, unit: number,
    place: Place, blocked: boolean): UiView {
    const key = node.id + ':' + node.type
    let view = old.get(key)
    if (!view) view = new UiView(node)
    view.node = node
    const modifiers = node.properties?.['modifiers'] as Record<string, Object> | undefined
    // 祖先禁用状态向下传递，命中层和原生开关据此禁用交互。
    const off = blocked || modifiers?.['disabled'] === true
    view.blocked = off
    this.applySizing(view, node, unit, place)
    next.set(key, view)
    const selected = this.selectedChildren(node, unit, view.hintH)
    const childPlace = this.childPlace(view, node, unit, place)
    view.children = selected.map(child => this.merge(old, next, child, unit, childPlace, off))
    return view
  }

  build() {
    Stack({ alignContent: Alignment.TopStart }) {
      if (this.root) {
        renderUiNode(this.root, this.loadImage, this.dictionary, this.clockOffset, this.send, this.lock)
      }
    }.width('100%').height('100%').onAreaChange((_, area) => {
      // 横竖屏和分屏变化后按新尺寸重新换算协议单位并更新布局。
      const w = Number(area.width)
      const h = Number(area.height)
      if (w === this.w && h === this.h) return
      this.w = w
      this.h = h
      this.reflow()
    })
  }
}
