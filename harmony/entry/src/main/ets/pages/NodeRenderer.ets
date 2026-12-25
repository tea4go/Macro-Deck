import { UiNode, labelOf } from './Protocol'
import { Part, arc, layout, word, lengthOf, numberOf, progress, timeLabel, elapsed } from './Layout'
import { SliderWidget } from './SliderWidget'

// 保留相同 ID 的原生节点，更新属性时不销毁滑块或正在识别的手势。
@Observed
class Layer {
  part: Part
  constructor(part: Part) { this.part = part }
}

interface Source { resourceId?: string; contentHash?: string }

// 资源限定在配对主机，避免加载节点指定的任意网址。
function resource(base: string, node: UiNode): string {
  const source = node.properties?.['source'] as Source | undefined
  return source?.resourceId ? base + '/api/ui/resources/' + encodeURIComponent(source.resourceId) +
    '?v=' + encodeURIComponent(source.contentHash ?? '') : ''
}

// 保留主机显式颜色，未指定颜色时按系统主题选取语义色。
function color(n: UiNode, key: string, fallback: ResourceColor): ResourceColor {
  const value = word(n, key)
  return /^#([\da-f]{6}|[\da-f]{8})$/i.test(value) ? value : fallback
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

// 图表统一以卡片内的局部坐标绘制，忽略非法采样。
function chart(p: Part): number[][] {
  const data = p.node.properties?.['points'] as number[] | undefined
  if (!Array.isArray(data)) return []
  const values = data.filter(v => Number.isFinite(v)).slice(-512)
  const top = Math.max(0.001, numberOf(p.node, 'plotTop', 1))
  return values.map((v, i) => [i * p.box.w / Math.max(1, values.length - 1),
    (1 - Math.min(1, Math.max(0, v / top))) * p.box.h])
}

@Component
struct PaintNode {
  @ObjectLink @Watch('changed') layer: Layer
  base: string = ''
  dictionary: Record<string, string> = {}
  clockOffset: number = 0
  lock: (active: boolean) => void = () => {}
  send: (node: string, name: string, value?: number | boolean) => void = () => {}
  @State private now: number = Date.now()
  @State private down: boolean = false
  private timer: number = -1
  private single: number = -1

  aboutToAppear(): void { this.changed() }

  private changed(): void {
    // 只有运行中的计时节点需要本地刷新，静态卡片不启动定时器。
    clearInterval(this.timer)
    this.now = Date.now() + this.clockOffset
    const p = this.layer.part
    const ref = progress(p.node)
    if (p.kind === 'macrodeck.dynamic-text' || (ref && ref.rate !== 0)) {
      this.timer = setInterval(() => { this.now = Date.now() + this.clockOffset }, 150)
    }
  }

  aboutToDisappear(): void {
    // 节点销毁后不派发延迟单击。
    clearInterval(this.timer)
    clearTimeout(this.single)
  }

  private activate(): void {
    // 只有声明双击的控件才延迟单击，其余按键直接响应。
    const n = this.layer.part.node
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

  // Builder 直接读取被观察的绘制项，避免按值传参导致同 ID 的圆环和文本停留在旧状态。
  @Builder
  hit() {
    // 点击区域与视觉装饰解耦，嵌套按钮按自身节点 ID 派发。
    Stack() {}.width('100%').height('100%').focusable(true)
      .backgroundColor(this.down ? '#240080FF' : Color.Transparent)
      .onTouch(e => {
        if (e.type === TouchType.Down) {
          this.down = true
          this.send(this.layer.part.node.id, 'press-start')
        } else if (e.type === TouchType.Up || e.type === TouchType.Cancel) {
          this.down = false
          this.send(this.layer.part.node.id, 'press-end')
        }
      })
      .onKeyEvent(e => {
        if (e.type !== KeyType.Up || (e.keyCode !== 2054 && e.keyCode !== 2050)) return false
        this.activate()
        return true
      })
      .gesture(GestureGroup(GestureMode.Exclusive,
        LongPressGesture({ duration: 500 }).onAction(() => this.send(this.layer.part.node.id, 'long-press')),
        TapGesture().onAction(() => this.activate())
      ))
  }

  @Builder
  textNode() {
    // 标题、说明和计时文字各自使用主机下发的字体比例与字重。
    Text(this.layer.part.kind === 'macrodeck.progress-text' || this.layer.part.kind === 'macrodeck.dynamic-text' ?
      timeLabel(this.layer.part.node, this.now) : labelOf(this.layer.part.node, this.dictionary) || word(this.layer.part.node, 'label'))
      .width('100%').height('100%').fontColor(ink(this.layer.part.node))
      .maxFontSize(Math.max(7, lengthOf(this.layer.part.node, 'size', this.layer.part.unit, this.layer.part.unit * 0.13)))
      .minFontSize(Math.max(5, lengthOf(this.layer.part.node, 'minSize', this.layer.part.unit, this.layer.part.unit * 0.055)))
      .fontWeight(word(this.layer.part.node, 'weight') === 'bold' ? FontWeight.Bold :
        word(this.layer.part.node, 'weight') === 'semibold' ? FontWeight.Medium : FontWeight.Normal)
      .textAlign(word(this.layer.part.node, 'align') === 'center' ? TextAlign.Center :
        word(this.layer.part.node, 'align') === 'end' ? TextAlign.End : TextAlign.Start)
      .maxLines(numberOf(this.layer.part.node, 'maxLines', 1)).textOverflow({ overflow: TextOverflow.Ellipsis })
  }

  @Builder
  paint() {
    // 绘制类型来自通用协议，业务组件名不参与分派。
    if (this.layer.part.kind === 'hit') {
      this.hit()
    } else if (this.layer.part.kind === 'surface') {
      Stack() {}.width('100%').height('100%').backgroundColor(color(this.layer.part.node, 'background', color(this.layer.part.node, 'color', Color.Transparent)))
        .borderRadius(word(this.layer.part.node, 'shape') === 'circle' ? this.layer.part.unit / 2 : lengthOf(this.layer.part.node, 'cornerRadius', this.layer.part.unit, 0))
    } else if (this.layer.part.kind === 'ui.slider') {
      SliderWidget({ level: numberOf(this.layer.part.node, 'level', 0), accent: color(this.layer.part.node, 'levelColor', $r('app.color.accent')),
        vertical: word(this.layer.part.node, 'direction') === 'vertical', step: Math.max(0.001, numberOf(this.layer.part.node, 'step', 0.01)),
        trackSize: Math.max(4, Math.min(13, lengthOf(this.layer.part.node, 'thickness', this.layer.part.unit, 6))),
        lock: this.lock, send: (name: string, value: number) => this.send(this.layer.part.node.id, name, value) })
    } else if (this.layer.part.kind === 'ui.toggle') {
      Toggle({ type: ToggleType.Switch, isOn: this.layer.part.node.properties?.['on'] === true })
        .onChange(v => this.send(this.layer.part.node.id, 'change', v))
    } else if (this.layer.part.kind === 'ui.gauge' || this.layer.part.kind === 'ui.dial') {
      // 主机角度以十二点为零，缺省圆弧在底部留出四分之一圈。
      // 底轨与进度共享同一组角度和圆角端点。
      Stack() {
        Polyline().width('100%').height('100%').points(arc(this.layer.part, 1)).fill(Color.Transparent)
          .stroke(color(this.layer.part.node, 'trackColor', $r('app.color.tab'))).strokeLineCap(LineCapStyle.Round)
          .strokeWidth(lengthOf(this.layer.part.node, 'thickness', this.layer.part.unit, this.layer.part.unit * 0.07))
        if (this.fraction(this.layer.part) > 0) {
          Polyline().width('100%').height('100%').points(arc(this.layer.part, this.fraction(this.layer.part))).fill(Color.Transparent)
            .stroke(color(this.layer.part.node, 'levelColor', $r('app.color.accent'))).strokeLineCap(LineCapStyle.Round)
            .strokeWidth(lengthOf(this.layer.part.node, 'thickness', this.layer.part.unit, this.layer.part.unit * 0.07))
        }
      }.width('100%').height('100%')
    } else if (this.layer.part.kind === 'ui.chart') {
      Polyline().width('100%').height('100%').points(chart(this.layer.part)).fill(Color.Transparent)
        .stroke(color(this.layer.part.node, 'color', $r('app.color.accent'))).strokeWidth(2)
    } else if (this.layer.part.kind === 'ui.range-bar' || this.layer.part.kind === 'macrodeck.progress-bar') {
      Progress({ value: this.fraction(this.layer.part), total: 1, type: ProgressType.Linear })
        .width('100%').color(color(this.layer.part.node, 'levelColor', $r('app.color.accent')))
    } else if (this.layer.part.kind === 'ui.image') {
      Image(resource(this.base, this.layer.part.node)).width('100%').height('100%')
        .objectFit(word(this.layer.part.node, 'fit') === 'cover' ? ImageFit.Cover : ImageFit.Contain)
    } else if (this.layer.part.kind === 'ui.icon') {
      // 使用简单几何轮廓，避免系统字体将播放符号替换成彩色表情。
      if (word(this.layer.part.node, 'icon') === 'pause') {
        Row({ space: this.layer.part.box.h * 0.22 }) {
          Rect().width(this.layer.part.box.h * 0.16).height('80%').fill(ink(this.layer.part.node))
          Rect().width(this.layer.part.box.h * 0.16).height('80%').fill(ink(this.layer.part.node))
        }.height('100%')
      } else if (word(this.layer.part.node, 'icon') === 'play') {
        Polygon().width(this.layer.part.box.h).height(this.layer.part.box.h).points([[1,1],[this.layer.part.box.h-1,this.layer.part.box.h/2],[1,this.layer.part.box.h-1]])
          .stroke(ink(this.layer.part.node)).fill(Color.Transparent).strokeWidth(1)
      } else {
        Text(symbol(this.layer.part.node)).fontSize(Math.min(this.layer.part.box.h, this.layer.part.box.w)).fontColor(ink(this.layer.part.node))
      }
    } else {
      this.textNode()
    }
  }

  private fraction(p: Part): number {
    // 进度条既可为主机固定值，也可随时间锚点推进。
    const ref = progress(p.node)
    return ref?.durationMs ? elapsed(ref, this.now) / ref.durationMs : numberOf(p.node, 'level', numberOf(p.node, 'end', 0))
  }

  build() {
    // 非交互节点不拦截下层手势，变换只作用于当前绘制项。
    Stack() { this.paint() }
      .width(this.layer.part.box.w).height(this.layer.part.box.h)
      .position({ x: this.layer.part.box.x, y: this.layer.part.box.y })
      .rotate({ angle: this.layer.part.rotation })
      .opacity(numberOf(this.layer.part.node, 'opacity', 1))
      .hitTestBehavior(!this.layer.part.disabled && ['hit','ui.slider','ui.toggle'].includes(this.layer.part.kind) ?
        HitTestMode.Default : HitTestMode.None)
  }
}

@Component
export struct NodeRenderer {
  @Prop @Watch('reflow') tree: UiNode
  base: string = ''
  dictionary: Record<string, string> = {}
  clockOffset: number = 0
  send: (node: string, name: string, value?: number | boolean) => void = () => {}
  lock: (active: boolean) => void = () => {}
  @State private layers: Layer[] = []
  private w: number = 0
  private h: number = 0

  private partKey(p: Part): string { return p.node.id + ':' + p.kind }

  private reflow(): void {
    // 按稳定节点 ID 对齐绘制层，尺寸和补丁更新复用旧实例。
    if (!this.w || !this.h) return
    const previous = new Map<string, Layer>()
    this.layers.forEach(layer => previous.set(this.partKey(layer.part), layer))
    const next = layout(this.tree, this.w, this.h).map(p => {
      const old = previous.get(this.partKey(p))
      if (!old) return new Layer(p)
      old.part = p
      return old
    })
    this.layers = next
  }

  build() {
    Stack({ alignContent: Alignment.TopStart }) {
      ForEach(this.layers, (layer: Layer, i: number) => {
        PaintNode({ layer: this.layers[i], base: this.base, dictionary: this.dictionary, clockOffset: this.clockOffset,
          send: this.send, lock: this.lock })
      }, (layer: Layer) => this.partKey(layer.part))
    }.width('100%').height('100%').onAreaChange((_, area) => {
      // 横竖屏和分屏变化后根据实际尺寸重新排版。
      this.w = Number(area.width)
      this.h = Number(area.height)
      this.reflow()
    })
  }
}
