import { preferences } from '@kit.ArkData'
import { util } from '@kit.ArkTS'
import { common } from '@kit.AbilityKit'
// 卡片仅接收图片加载回调。
import { image } from '@kit.ImageKit'
import { Host, Body, forget } from './Host'
// 在原生层解析资源引用和控件类型。
// 触觉反馈只在本地执行，不改变主机事件。
import { vibrator } from '@kit.SensorServiceKit'
import { endpoint, Folder, Widget, UiNode, patchTree, interaction, target, touchDuration, resumeAction } from './Protocol'

// 拖动状态独立于主机快照。
import { NodeRenderer } from './NodeRenderer'
import { cellSize } from './Layout'

// 显示模型与组件会话绑定，切换目录后旧会话不能再触发动作。
@Observed
class Card {
  widget: Widget
  session: string = ''
  revision: number = -1
  tree?: UiNode
  label: string = '同步中…'


  // 目录切换才更换卡片实例，增量回传只修改属性。
  constructor(widget: Widget) {
    this.widget = widget
  }
}

// 分别约束主机命令的参数类型。
interface Report { folderId: string; clientId: string; navigationToken?: string; isResync: boolean }
interface OpenWidget { widgetId: string }
interface Attach { sessionId: string }


// 只观察当前卡片，标签和版本变化时保留已有手势实例。
@Component
struct DeckTile {
  @ObjectLink card: Card
  emit: (item: Card, event: string, value?: number | boolean, id?: string) => void = () => {}
  lock: (active: boolean) => void = () => {}

  // 通过当前会话获取图标。
  loadImage?: (path: string) => Promise<image.PixelMap>
  dictionary: Record<string, string> = {}
  clockOffset: number = 0
  @Prop side: number

  build() {
    // 卡片负责外观与占位，协议节点决定内部布局和交互。
    Stack() {
      if (this.card.tree) {
        NodeRenderer({ tree: this.card.tree, loadImage: this.loadImage, dictionary: this.dictionary, clockOffset: this.clockOffset,
          lock: this.lock, send: (node: string, name: string, value?: number | boolean) => {
            this.emit(this.card, name, value, node)
          } })
      } else {
        Text(this.card.label).fontSize(11).fontColor($r('app.color.secondary_text'))
      }
    }.width('100%').height('100%').backgroundColor($r('app.color.surface'))
      .borderRadius(this.side * 0.18).clip(true)
      .shadow({ radius: 6, offsetY: 3, color: $r('app.color.tile_shadow') })
  }
}

@Entry
@Component
struct Index {
  // 保存最近的连接偏好，不把配对码写入磁盘。
  @State address: string = ''
  @State secure: boolean = false
  // 触觉偏好与配对凭据分开保存。
  @State haptics: boolean = true
  private secondPulse: number = -1
  private softEffect: boolean = false
  @State code: string = ''
  @State status: string = ''
  @State busy: boolean = false
  @State online: boolean = false
  @State privacy: boolean = false
  // 多指操作时最后一个滑块松开才能恢复滚动。
  @State private locks: number = 0
  @State cards: Card[] = []
  @State folders: Folder[] = []
  @State folder: string = ''
  @State rows: number = 3
  @State cols: number = 5
  // 仅在需要操作时弹出导航和断开入口。
  @State private optionsOpen: boolean = false
  @State widthVp: number = 360
  @State heightVp: number = 600
  private store?: preferences.Preferences
  private clientId: string = ''
  private host?: Host
  private retry: number = -1
  private reload: number = -1
  private attempts: number = 0
  private generation: number = 0
  private history: string[] = []
  // 区分用户主动断开与页面临时隐藏。
  private foreground: boolean = false
  private resumeEnabled: boolean = false
  private visibilityEpoch: number = 0

  aboutToAppear(): void {
    // 预先探测系统预设，避免触摸时等待能力查询。
    try {
      vibrator.isSupportEffect('haptic.effect.soft').then((ok: boolean) => { this.softEffect = ok }).catch(() => {})
    } catch { /* 无振动器的设备仍可使用面板 */ }
    // 复用原有地址和客户端标识，不迁移旧版授权。
    try {
      this.store = preferences.getPreferencesSync(this.getUIContext().getHostContext() as common.UIAbilityContext, { name: 'deck' })
      this.clientId = this.store.getSync('id', '') as string
      this.address = this.store.getSync('address', '') as string
      this.secure = this.store.getSync('secure', false) as boolean
      this.haptics = this.store.getSync('haptics', true) as boolean
      // 兼容旧版本已保存的配对地址。
      this.resumeEnabled = !!this.address && (this.store.getSync('resume', true) as boolean)
      this.folder = this.store.getSync('lastFolder', '') as string
    } catch { this.status = '本地设置不可用' }
  }

  onBackPress(): boolean {
    // 返回键退出连接，避免在后台执行宏。
    // 先关闭菜单，避免误断开。
    if (this.optionsOpen) { this.optionsOpen = false; return true }
    if (!this.online && !this.busy) return false
    this.disconnect()
    return true
  }

  // 只保存恢复意愿及目录，不保存配对码或访问令牌。
  private remember(enabled: boolean): void {
    this.resumeEnabled = enabled
    try {
      this.store?.putSync('resume', enabled)
      this.store?.putSync('lastFolder', enabled ? this.folder : '')
      this.store?.flush().catch(() => {})
    } catch { this.status = '无法保存连接偏好' }
  }

  // 主动断开和取消优先于自动恢复。
  private disconnect(): void {
    this.remember(false)
    this.history = []
    this.folder = ''
    this.stop('已断开')
  }

  onPageHide(): void {
    // 保留现有会话，停止后台重试和延迟震动。
    this.foreground = false
    this.visibilityEpoch++
    this.optionsOpen = false
    clearTimeout(this.secondPulse)
    if (this.busy && !this.host) this.stop('连接已暂停')
  }

  onPageShow(): void {
    // 冷启动直接续期，短暂离开则检查原实时通道。
    if (this.foreground) return
    this.foreground = true
    const epoch = ++this.visibilityEpoch
    const action = resumeAction(this.resumeEnabled, this.busy, this.online)
    if (action === 'skip') return
    const host = this.host
    if (action === 'connect' || !host) {
      this.attempts = 0
      this.connect(true)
      return
    }
    // 同步当前目录，不重放按钮事件，忽略上一次前台探测的迟到结果。
    host.call('ReportFolderChanged', { folderId: this.folder, clientId: this.clientId,
      isResync: true } as Report, 3000).catch(() => {
      if (this.host === host && epoch === this.visibilityEpoch) this.connect(true)
    })
  }

  aboutToDisappear(): void { this.stop('') }

  private stop(reason: string): void {
    // 不在离开面板后补发双击的第二次震动。
    clearTimeout(this.secondPulse)
    // 先作废在途请求，再释放网络资源。
    this.generation++
    clearTimeout(this.retry)
    clearTimeout(this.reload)
    const old = this.host
    this.host = undefined
    old?.close()
    // 离开面板时收起浮层。
    this.optionsOpen = false
    this.online = false
    this.busy = false
    // 旧目录的手势不应锁住新面板。
    this.locks = 0
    this.cards = []
    this.folders = []
    this.status = reason
  }

  private retryLater(reason: string): void {
    // 自动重连只恢复订阅，不重复配对或补发按键事件。
    this.stop(reason)
    // 后台断网等返回前台再恢复。
    if (!this.foreground || this.attempts >= 3) return
    this.busy = true
    this.attempts++
    this.status = reason + '，正在重连 ' + this.attempts + '/3'
    this.retry = setTimeout(() => { this.connect(true) }, this.attempts * 3000)
  }

  private async connect(retry: boolean = false): Promise<void> {
    // 即使粘贴了完整链接也要校验协议和端口。
    const base = endpoint(this.address, this.secure)
    if (!base || (this.code && !/^\d{6}$/.test(this.code))) {
      this.status = '请检查地址、加密选项与六位配对码'
      return
    }
    // 手动发起连接时清除上一主机的导航路径。
    if (!retry) {
      this.attempts = 0
      this.history = []
      this.folder = ''
      this.remember(false)
    }
    this.stop('正在验证主机授权…')
    this.busy = true
    const host = new Host(base)
    this.host = host
    // 自动恢复只使用安全存储的授权。
    const code = retry ? '' : this.code
    this.code = ''
    try {
      // 连接对象的身份用于排除上一次连接的迟到通知。
      if (!this.clientId) this.clientId = util.generateRandomUUID()
      this.store?.putSync('id', this.clientId)
      this.store?.putSync('address', this.address)
      this.store?.putSync('secure', this.secure)
      this.store?.flush().catch(() => {})
      host.onLost = reason => { if (this.host === host) this.retryLater(reason) }
      host.onMessage = (type, body) => { if (this.host === host) this.receive(type, body) }
      await host.connect(code, this.clientId)
      if (this.host !== host) return
      this.folders = host.folders
      this.busy = false
      this.online = true
      this.attempts = 0
      // 仅保留当前配置仍有效的返回路径。
      this.history = this.history.filter(id => this.folders.some(f => f.id === id))
      this.resumeEnabled = true
      this.showFolder(retry ? this.folder : '')
    } catch (err) {
      if (this.host !== host) return
      // 只展示客户端生成的中文错误信息。
      const message = err instanceof Error && /^[一-龥]/.test(err.message) ? err.message : '连接失败，请检查网络、证书和主机地址'
      if (retry && !message.includes('配对码')) this.retryLater(message)
      else {
        // 授权失效时停止自动尝试，网络问题不清除偏好。
        if (message.includes('配对码')) this.remember(false)
        this.stop(message)
      }
    }
  }

  private async clearHistory(): Promise<void> {
    // 只清除输入地址对应的授权，不影响其他主机。
    const base = endpoint(this.address, this.secure)
    if (!base) { this.status = '请先填写要清除的主机地址'; return }
    try {
      await forget(base)
      this.disconnect()
      this.store?.deleteSync('address')
      await this.store?.flush()
      this.address = ''
      this.code = ''
      this.status = '本机授权已清除，请在电脑端移除对应设备'
    } catch { this.status = '清除授权失败' }
  }

  private showFolder(id: string, token?: string): void {
    // 默认目录和父级尺寸按主机配置解析。
    const host = this.host
    if (!host) return
    const folder = this.folders.find(f => f.id === id) ?? this.folders.find(f => f.isDefault) ?? this.folders[0]
    const generation = ++this.generation
    for (const card of this.cards) {
      if (card.session) host.call('CloseUiSession', [card.session]).catch(() => {})
    }
    // 旧目录的手势不应锁住新面板。
    this.locks = 0
    this.cards = []
    if (!folder) { this.status = '请在电脑端创建文件夹'; return }
    this.folder = folder.id
    // 只记录主机确实存在的目录。
    this.remember(true)
    let columns = folder.columns
    let rows = folder.rows
    let parent = folder.parentId
    for (let i = 0; parent && i < this.folders.length; i++) {
      const inherited = this.folders.find(f => f.id === parent)
      columns = columns ?? inherited?.columns
      rows = rows ?? inherited?.rows
      parent = inherited?.parentId
    }
    this.cols = Math.min(64, Math.max(1, columns || host.profile?.defaultColumns || 5))
    this.rows = Math.min(64, Math.max(1, rows || host.profile?.defaultRows || 3))
    // 上报目录后再订阅组件，注册表先于快照建立。
    host.call('ReportFolderChanged', { folderId: folder.id, clientId: this.clientId,
      navigationToken: token, isResync: !token } as Report).catch(() => {})
    this.status = ''
    this.cards = (folder.widgets ?? []).map((widget: Widget): Card => {
      // 卡片引用在整个会话中保持不变。
      return new Card(widget)
    })
    this.cards.forEach(card => { this.open(host, card, generation) })
  }

  private async open(host: Host, card: Card, generation: number): Promise<void> {
    // 组件打开与挂接分两步；切换目录期间产生的孤立会话及时关闭。
    try {
      const reply = await host.call('OpenWidgetUiSession', [{ widgetId: card.widget.id } as OpenWidget])
      if (!reply.accepted || !reply.sessionId) throw new Error()
      if (generation !== this.generation) {
        await host.call('CloseUiSession', [reply.sessionId])
        return
      }
      card.session = reply.sessionId
      const attached = await host.call('AttachUiSession', [{ sessionId: card.session } as Attach])
      if (!attached.accepted) throw new Error()
    } catch {
      if (this.generation === generation) {
        card.label = card.widget.type + ' · 暂不可用'
      }
    }
  }

  private refresh(profile?: string, folder?: string, token?: string): void {
    // 合并电脑编辑面板时连续到达的通知。
    clearTimeout(this.reload)
    const host = this.host
    if (!host) return
    this.reload = setTimeout(() => {
      host.load(profile).then(() => {
        if (host !== this.host) return
        this.folders = host.folders
        this.showFolder(folder ?? this.folder, token)
      }).catch(() => { if (host === this.host) this.status = '刷新失败，请重新连接' })
    }, 250)
  }

  private receive(type: string, body: Body): void {
    // 目录导航和组件集合更新与单个组件的树更新分开处理。
    if (!this.online) return
    if (type === 'FolderNavigationEvent') {
      const current = this.folders.find(f => f.id === this.folder)
      if (body.command === 'changeTo' && body.folderId) {
        this.history.push(this.folder)
        if (body.profileId && body.profileId !== this.host?.profile?.id) this.refresh(body.profileId, body.folderId, body.navigationToken)
        else this.showFolder(body.folderId, body.navigationToken)
      } else if (body.command === 'parent' && current?.parentId) this.showFolder(current.parentId)
      else if (body.command === 'back') this.showFolder(this.history.pop() ?? '')
      return
    }
    if (/^(Folder|Widget|Profile)/.test(type)) { this.refresh(); return }
    const card = this.cards.find(c => c.session && c.session === body.sessionId)
    if (!card) return
    // 属性变动本地合并，丢帧或结构变动时请求主机重发快照。
    if (type === 'UiSessionTreeUpdatedEvent' && body.tree && typeof body.revision === 'number') {
      if (body.revision < card.revision) return
      card.tree = body.tree.root ?? body.tree
      card.revision = body.revision
    } else if (type === 'UiSessionPatchedEvent' && body.patch && card.tree) {
      const next = patchTree(card.tree, card.revision, body.patch)
      if (!next) {
        this.host?.call('AttachUiSession', [{ sessionId: card.session } as Attach]).catch(() => this.refresh())
        return
      }
      card.tree = next
      card.revision = body.patch.toRevision
    } else if (type === 'UiSessionInvalidatedEvent' || type === 'UiSessionClosedEvent') {
      this.refresh()
      return
    } else return
  }

  // 系统预设不可用时按毫秒反馈，遵循系统触摸震动设置。
  private pulse(ms: number): void {
    if (!this.haptics || !this.online) return
    try {
      // 长按直接使用定时震动，避免硬触感预设在部分机型上过短。
      if (ms !== 15 || !this.softEffect) {
        vibrator.startVibration({ type: 'time', duration: ms }, { usage: 'touch' }).catch(() => {})
      } else {
        // 预设调用失败时退回短震，后续按键不重复尝试失败的预设。
        vibrator.startVibration({ type: 'preset', effectId: 'haptic.effect.soft', count: 1 }, { usage: 'touch' }).catch(() => {
          this.softEffect = false
          this.pulse(ms)
        })
      }
    } catch { /* 设备不支持时不阻断按键 */ }
  }

  // 开启时立即试震，关闭时取消待发的第二个脉冲。
  private setHaptics(enabled: boolean): void {
    this.haptics = enabled
    clearTimeout(this.secondPulse)
    if (enabled) this.pulse(15)
    try {
      this.store?.putSync('haptics', enabled)
      this.store?.flush().catch(() => { this.status = '触觉设置未保存' })
    } catch { this.status = '触觉设置未保存' }
  }

  private emit(card: Card, event: string, value?: number | boolean, id?: string): void {
    // 以最新版本派发，禁用、过期或不支持的动作一律跳过。
    const host = this.host
    // 不在后台执行延迟到达的手势。
    if (!this.foreground || !host || !card.tree || !this.cards.some(c => c.session === card.session)) return
    const node = target(card.tree, event, id)
    if (!node) return
    // 校验通过即反馈，双击由本地定时器分隔两次短震。
    const ms = touchDuration(event, node.type)
    if (this.haptics && ms > 0) {
      clearTimeout(this.secondPulse)
      this.pulse(ms)
      if (event === 'double-press') this.secondPulse = setTimeout(() => this.pulse(ms), 90)
    }
    host.call('SendUiEvent', interaction(card.session, card.revision, node.id, event, value)).then(reply => {
      if (host === this.host) this.status = reply.accepted ? '' : '主机未接受此操作'
    }).catch(() => { if (host === this.host) this.status = '未收到动作确认，请检查电脑状态' })
  }

  private side(): number {
    // 正方形单元格和等距间隙在多个窗口尺寸下保持一致。
    return cellSize(this.widthVp - 16, this.heightVp - 16, this.cols, this.rows, 7)
  }

  private slots(): number[] {
    // 空格也显示，避免稀疏配置改变视觉位置。
    const result: number[] = []
    for (let i = 0; i < this.cols * this.rows; i++) result.push(i)
    return result
  }

  @Builder
  board() {
    // 使用逻辑坐标定位，跨列和跨行时补偿内部间隙。
    Stack({ alignContent: Alignment.TopStart }) {
      ForEach(this.slots(), (i: number) => {
        Stack() {}.width(this.side()).height(this.side()).borderRadius(this.side() * 0.18)
          .backgroundColor($r('app.color.empty_cell')).hitTestBehavior(HitTestMode.None)
          .position({ x: i % this.cols * (this.side() + 7), y: Math.floor(i / this.cols) * (this.side() + 7) })
      }, (i: number) => String(i))
      ForEach(this.cards, (card: Card, index: number) => {
        Stack() {
          // 断开后取消加载，不向其他主机发送请求。
          DeckTile({ card: this.cards[index], side: this.side(),
            loadImage: (path: string) => this.host?.loadImage(path) ?? Promise.reject(new Error('已断开')),
            dictionary: this.host?.dictionary ?? {}, clockOffset: this.host?.offsetMs ?? 0,
            emit: (item: Card, event: string, value?: number | boolean, id?: string) => {
              this.emit(item, event, value, id)
            }, lock: (active: boolean) => {
              this.locks = Math.max(0, this.locks + (active ? 1 : -1))
            } })
        }.width((this.side() + 7) * Math.max(card.widget.width || 1, 1) - 7)
          .height((this.side() + 7) * Math.max(card.widget.height || 1, 1) - 7)
          .position({ x: card.widget.positionX * (this.side() + 7), y: card.widget.positionY * (this.side() + 7) })
      }, (card: Card) => this.generation + ':' + card.widget.id)
    }.width((this.side() + 7) * this.cols - 7).height((this.side() + 7) * this.rows - 7)
  }

  @Builder
  panel() {
    // 常规面板双向居中，仅在最小触摸尺寸不足时启用滚动。
    Stack({ alignContent: Alignment.TopEnd }) {
      Scroll() {
        Scroll() {
          Stack() { this.board() }
            .width(Math.max(this.widthVp, (this.side() + 7) * this.cols + 9))
            .height(Math.max(this.heightVp, (this.side() + 7) * this.rows + 9))
        }.scrollable(ScrollDirection.Horizontal).width('100%')
          .enableScrollInteraction(this.locks === 0).edgeEffect(EdgeEffect.None)
      }.width('100%').height('100%').enableScrollInteraction(this.locks === 0).edgeEffect(EdgeEffect.None)
        .onAreaChange((_, area) => {
          this.widthVp = Number(area.width)
          this.heightVp = Number(area.height)
        })
      // 浮层收纳不常用的主机管理操作，不挤压面板。
      if (this.optionsOpen) {
        Stack() {}.width('100%').height('100%').backgroundColor('#38000000').onClick(() => this.optionsOpen = false)
        Column({ space: 10 }) {
          // 没有主机配置名称时沿用桌面应用名。
          Text(this.host?.profile?.name ?? $r('app.string.app_name')).fontWeight(FontWeight.Bold).fontColor($r('app.color.primary_text'))
          if (this.folders.length > 1) {
            Scroll() {
              Column({ space: 6 }) {
                ForEach(this.folders, (f: Folder) => {
                  Button(f.name).width('100%').onClick(() => {
                    this.optionsOpen = false
                    if (this.folder !== f.id) {
                      // 仅对手动选择目录反馈，主机推送的跳转不重复震动。
                      this.pulse(10)
                      this.history.push(this.folder)
                      this.showFolder(f.id)
                    }
                  })
                }, (f: Folder) => f.id)
              }
            // 横屏时为触觉开关和断开按钮留出空间。
            }.constraintSize({ maxHeight: Math.max(44, Math.min(this.heightVp * 0.45, this.heightVp - 230)) })
          }
          // 面板菜单中提供本机触觉开关。
          Row() {
            Text('触觉反馈').fontColor($r('app.color.primary_text'))
            Blank()
            Toggle({ type: ToggleType.Switch, isOn: this.haptics }).accessibilityText('触觉反馈')
              .onChange(enabled => this.setHaptics(enabled))
          }.width('100%')
          Button('断开连接').width('100%').backgroundColor($r('app.color.tab'))
            .fontColor($r('app.color.primary_text')).onClick(() => this.disconnect())
        }.padding(16).width(216).borderRadius(20).backgroundColor($r('app.color.surface'))
          .margin({ top: 56, right: 10 })
      }
      Button(this.optionsOpen ? '×' : '•••').width(40).height(40).margin(8)
        .fontColor($r('app.color.secondary_text')).backgroundColor($r('app.color.tab')).opacity(0.75)
        .accessibilityText('面板设置').onClick(() => this.optionsOpen = !this.optionsOpen)
    }.width('100%').layoutWeight(1)
  }

  @Builder
  login() {
    // 手机竖屏和大屏共用限宽表单，首次配对后可留空续期。
    Scroll() {
      Column({ space: 16 }) {
        Image($r('app.media.keypad')).width(76).height(76).borderRadius(20)
        // 两个输入框共用主题颜色，避免浅色系统下文本不可见。
        // 首页与启动器共享同一名称资源。
        Text($r('app.string.app_name')).fontSize(30).fontWeight(FontWeight.Bold).fontColor($r('app.color.primary_text'))
        Text('打开电脑端 Macro Deck 3.x 的网络面板，填写局域网地址。已配对的电脑可留空配对码。')
          .fontSize(16).lineHeight(24).fontColor($r('app.color.secondary_text'))
        TextInput({ text: this.address, placeholder: '电脑地址，例如 192.168.1.10:8193' })
          .backgroundColor($r('app.color.surface')).fontColor($r('app.color.primary_text')).placeholderColor($r('app.color.hint'))
          .enabled(!this.busy).onChange(v => this.address = v)
        Row() {
          Text(this.secure ? '加密连接 · 默认 8194' : '明文连接 · 仅限可信网络')
            .fontSize(14).fontColor($r('app.color.secondary_text')).layoutWeight(1)
          Toggle({ type: ToggleType.Switch, isOn: this.secure }).enabled(!this.busy)
            .onChange(v => this.secure = v)
        }.width('100%')
        TextInput({ text: this.code, placeholder: '六位配对码' }).type(InputType.NUMBER_PASSWORD)
          .backgroundColor($r('app.color.surface')).fontColor($r('app.color.primary_text')).placeholderColor($r('app.color.hint'))
          .maxLength(6).enabled(!this.busy).onChange(v => this.code = v)
        Button(this.busy ? '取消连接' : '连接电脑').width('100%').height(48)
          .backgroundColor($r('app.color.accent')).fontColor($r('app.color.on_accent')).onClick(() => {
            if (this.busy) this.disconnect()
            else this.connect()
          })
        Button(this.privacy ? '收起隐私说明' : '隐私与本地数据').backgroundColor(Color.Transparent)
          .fontColor($r('app.color.link')).onClick(() => this.privacy = !this.privacy)
        if (this.privacy) {
          Text('应用向指定电脑发送配对信息、设备标识及控件操作，接收配置和面板数据。地址和标识保存在本机，续期凭据存入系统安全资产。明文连接可能被监听。撤销授权请在电脑端移除设备。')
            .fontColor($r('app.color.secondary_text')).fontSize(14).lineHeight(22)
          Button('清除此电脑的本机授权').enabled(!this.busy).onClick(() => { this.clearHistory() })
        }
      }.width('100%').constraintSize({ maxWidth: 440 }).padding({ top: 20, bottom: 20 })
    }.width('100%').layoutWeight(1)
  }

  build() {
    // 连接状态与错误信息独立于滚动区，避免在小窗口中被遮挡。
    Column({ space: 12 }) {
      if (this.online) { this.panel() } else { this.login() }
      // 状态提示在两种背景上都保持可读。
      if (this.status) { Text(this.status).fontColor($r('app.color.notice')).fontSize(15) }
    }.width('100%').height('100%').padding(this.online ? 0 : 16).backgroundColor($r('app.color.background'))
  }
}
