import { SliderSync } from './SliderSync'

// 将手势状态限制在单个滑块内部，避免每帧触发整张面板更新。
@Component
export struct SliderWidget {
  @Prop @Watch('receive') level: number
  // 轨道、步长和方向随协议节点变化，保留原有同步状态。
  @Prop accent: ResourceColor = $r('app.color.accent')
  @Prop step: number = 0.01
  @Prop vertical: boolean = false
  @Prop trackSize: number = 8
  @State private local: number = 0
  lock: (active: boolean) => void = () => {}
  send: (event: string, value: number) => void = () => {}
  private sync: SliderSync = new SliderSync()
  private settle: number = -1
  private held: boolean = false

  aboutToAppear(): void {
    // 首帧直接使用主机位置。
    this.local = this.level
  }

  private receive(): void {
    // 即使被保护期拦下，最新的 level 仍由 @Prop 保留。
    if (this.sync.accept(this.level)) {
      clearTimeout(this.settle)
      this.local = this.level
    }
  }

  private begin(): void {
    // 触摸按下先锁定面板，移动时再锁会让外层抢走手势。
    if (this.held) return
    clearTimeout(this.settle)
    this.sync.begin()
    this.held = true
    this.lock(true)
  }

  private release(): void {
    // 抬起、取消与页面销毁可能重复到达。
    if (this.held) this.lock(false)
    this.held = false
  }

  private cancel(): void {
    // 取消时回到主机实际值，绝不额外提交。
    clearTimeout(this.settle)
    this.sync.reset()
    this.release()
    this.local = this.level
  }

  aboutToDisappear(): void {
    // 切换目录时释放定时器和滚动锁。
    clearTimeout(this.settle)
    this.sync.reset()
    this.release()
  }

  build() {
    // 触摸区占满布局分配的空间，视觉圆点随卡片缩放。
    Slider({ min: 0, max: 1, step: this.step, value: this.local, direction: this.vertical ? Axis.Vertical : Axis.Horizontal })
      .width('100%').height('100%').selectedColor(this.accent).trackThickness(this.trackSize)
      .blockSize({ width: this.trackSize * 2, height: this.trackSize * 2 }).blockColor($r('app.color.primary_text'))
      // 官方协议垂直滑块底部为 0、顶部为 1；ArkUI 原生 Vertical 方向相反，旋转 180 度对齐。
      .rotate({ angle: this.vertical ? 180 : 0 })
      .onTouch(e => {
        // 部分设备在 End 前送达 Up，延迟检查以兼容未形成拖动的轻触。
        if (e.type === TouchType.Down) this.begin()
        if (e.type === TouchType.Cancel) this.cancel()
        if (e.type === TouchType.Up && this.held) {
          this.settle = setTimeout(() => { if (this.held) this.cancel() }, 80)
        }
      })
      .onChange((value, mode) => {
        // 鼠标和键盘可能没有 TouchDown，按需初始化。
        this.begin()
        this.local = value
        if (mode === SliderChangeMode.Begin) return
        if (mode === SliderChangeMode.Moving) {
          if (this.sync.preview(value, Date.now())) this.send('adjust', value)
          return
        }
        // change 只在松手或点击时发一次，保留仅支持 adjust 的控件。
        clearTimeout(this.settle)
        if (this.sync.finish(value)) this.send('adjust', value)
        this.send('change', value)
        this.release()
        // 遇到主机限幅或拒绝时，以最新回传为准。
        this.settle = setTimeout(() => {
          this.sync.reset()
          this.local = this.level
        }, 450)
      })
  }
}
