import { image } from '@kit.ImageKit'
import { http, webSocket } from '@kit.NetworkKit'
import { asset } from '@kit.AssetStoreKit'
import { util } from '@kit.ArkTS'
// 连接和手动切换共用配置选择规则。
import { Folder, Profile, UiNode, Patch, request, socketUrl, selectProfile, Widget } from './Protocol'

// 认证响应与面板数据分离，禁止将凭据传给界面。
interface Auth {
  accessToken: string
  expiresInSeconds: number
  device?: Device
}
interface Device {
  deviceId?: string
  deviceSecret?: string
  startupProfileId?: string
}
// 设备信息采用主机已支持的客户端类型。
interface Enrollment extends Device {
  clientType: string
  proposedName: string
  platform: string
  formFactor: string
}
interface Stored {
  cookie: string
  device?: Device
}
interface Ticket { value: string }
interface Profiles { profiles: Profile[] }
// 内置天气等组件以翻译键描述文本。
interface Catalog { translations: Record<string, string> }
// 使用主机的时间基准处理跨设备计时。
interface ClockSample { utcMs: number }
interface Folders { folders: Folder[] }

// 消息和响应共用信封，使用 correlationId 定位等待中的请求。
export interface Body {
  // 详情弹窗由主机提供标题和独立的界面会话。
  modalId?: string
  title?: Object
  folder?: Folder
  widgetIds?: string[]
  // 单项和批量更新通知用于定位需要重新订阅的卡片。
  widgetId?: string
  widget?: Widget
  widgets?: Widget[]
  accepted?: boolean
  sessionId?: string
  tree?: UiNode
  revision?: number
  patch?: Patch
  folderId?: string
  command?: string
  navigationToken?: string
  profileId?: string
}
interface Frame {
  kind: string
  protocolVersion: number
  type?: string
  id?: string
  correlationId?: string
  payload?: Body
}
interface Pending {
  timer: number
  resolve: (value: Body) => void
  reject: (err: Error) => void
}

// 按来源隔离刷新凭据，普通偏好设置只保存地址和随机客户端标识。
function alias(base: string): asset.AssetMap {
  const attrs: asset.AssetMap = new Map()
  attrs.set(asset.Tag.ALIAS, new util.TextEncoder().encodeInto('deck:' + base))
  return attrs
}

export async function forget(base: string): Promise<void> {
  // 未配对的主机没有资产，允许重复清理。
  try { await asset.remove(alias(base)) } catch (err) {
    if (err.code !== asset.ErrorCode.NOT_FOUND) throw new Error('无法清除本机授权')
  }
}

async function stored(base: string): Promise<Stored> {
  // 仅在连接时读取当前主机的资产。
  const query = alias(base)
  query.set(asset.Tag.RETURN_TYPE, asset.ReturnType.ALL)
  try {
    const rows = await asset.query(query)
    const bytes = rows[0].get(asset.Tag.SECRET) as Uint8Array
    return JSON.parse(util.TextDecoder.create().decodeToString(bytes)) as Stored
  } catch (err) {
    if (err.code !== asset.ErrorCode.NOT_FOUND) throw new Error('读取安全存储失败')
    return { cookie: '' }
  }
}

async function save(base: string, state: Stored): Promise<void> {
  // 刷新令牌会轮换，覆盖对应主机的旧版本。
  const attrs = alias(base)
  attrs.set(asset.Tag.SECRET, new util.TextEncoder().encodeInto(JSON.stringify(state)))
  attrs.set(asset.Tag.ACCESSIBILITY, asset.Accessibility.DEVICE_UNLOCKED)
  attrs.set(asset.Tag.CONFLICT_RESOLUTION, asset.ConflictResolution.OVERWRITE)
  // 不能静默丢失下一次登录所需的凭据。
  try { await asset.add(attrs) } catch { throw new Error('系统安全存储写入失败') }
}

export class Host {
  // 一个实例仅负责一次连接，关闭后所有异步回调失效。
  private base: string
  private token: string = ''
  private secrets: Stored = { cookie: '' }
  private socket = webSocket.createWebSocket()
  private waiting = new Map<string, Pending>()
  private seq: number = 0
  private refreshTimer: number = -1
  private watchdog: number = -1
  private closed: boolean = false
  private ready: boolean = false
  // 选择器与目录使用同一批响应，过期请求不能覆盖新选择。
  profiles: Profile[] = []
  private loadVersion: number = 0
  profile?: Profile
  folders: Folder[] = []
  // 词典保持在当前主机的内存里，切换电脑时释放。
  dictionary: Record<string, string> = {}
  // 每次重连重新估算时差。
  offsetMs: number = 0
  onMessage: (type: string, data: Body) => void = () => {}
  onLost: (reason: string) => void = () => {}

  constructor(base: string) {
    this.base = base
  }

  // 仅在当前主机连接内保留有版本号的压缩图片，避免回到缓存页面时重新下载。
  private pictures: Map<string, ArrayBuffer> = new Map()
  private pictureOrder: string[] = []

  // 每个视图独立解码，释放旧视图时不影响其他组件的像素对象。
  private async decodePicture(bytes: ArrayBuffer): Promise<image.PixelMap> {
    const source = image.createImageSource(bytes)
    try {
      return await source.createPixelMap()
    } finally {
      await source.release()
    }
  }

  // 受保护的图标必须使用当前会话，禁止跟随重定向携带凭据。
  async loadImage(path: string): Promise<image.PixelMap> {
    if (this.closed || !this.token || !path.startsWith('/api/ui/resources/')) throw new Error('图标请求无效')
    const cached = this.pictures.get(path)
    if (cached) return this.decodePicture(cached)
    const client = http.createHttp()
    try {
      const result = await client.request(this.base + path, {
        header: { 'Authorization': 'Bearer ' + this.token }, usingCache: false, maxRedirects: 0,
        connectTimeout: 6000, readTimeout: 10000, expectDataType: http.HttpDataType.ARRAY_BUFFER
      })
      if (this.closed || result.responseCode !== 200) throw new Error('图标请求失败 ' + result.responseCode)
      // 缓存最多 48 张小图，压缩数据总量上限 12 MiB。
      const bytes = result.result as ArrayBuffer
      const bitmap = await this.decodePicture(bytes)
      if (!this.closed && path.includes('?v=') && bytes.byteLength <= 262144 && !this.pictures.has(path)) {
        this.pictures.set(path, bytes)
        this.pictureOrder.push(path)
        if (this.pictureOrder.length > 48) this.pictures.delete(this.pictureOrder.shift()!)
      }
      return bitmap
    } finally {
      client.destroy()
    }
  }

  private async api(path: string, body?: string, auth: boolean = false): Promise<string> {
    // 不跟随跨主机重定向，刷新 Cookie 只发送至续期接口。
    const client = http.createHttp()
    const headers: Record<string, string> = { 'Content-Type': 'application/json', 'X-MacroDeck-Ui-Protocol': '1' }
    if (this.token && !auth) headers['Authorization'] = 'Bearer ' + this.token
    if (path === 'auth/refresh') headers['Cookie'] = this.secrets.cookie
    try {
      const result = await client.request(this.base + '/api/' + path, {
        method: body === undefined ? http.RequestMethod.GET : http.RequestMethod.POST,
        header: headers, extraData: body, usingCache: false, connectTimeout: 6000, readTimeout: 10000,
        maxRedirects: 0, expectDataType: http.HttpDataType.STRING
      })
      if (this.closed) throw new Error('连接已取消')
      if (result.responseCode === 401 || result.responseCode === 403) throw new Error('授权失效，请输入新的配对码')
      if (result.responseCode < 200 || result.responseCode >= 300) throw new Error('主机请求失败 ' + result.responseCode)
      // HarmonyOS 不同系统版本分别通过 header 和 cookies 暴露 Set-Cookie。
      if (auth) {
        const cookies = (result.header as Record<string, string[]>)['set-cookie'] ?? []
        const match = (String(cookies) + ';' + result.cookies).match(/(?:^|[\s,;])(md_refresh_[^=\s;,]+=[^;\s,]+)/)
        if (match) this.secrets.cookie = match[1]
      }
      return result.result as string
    } catch (err) {
      // 不展示网络栈可能携带的授权信息。
      if (err.code) throw new Error('网络请求失败，请检查地址和证书')
      // 将已清理的错误统一为 ArkTS Error。
      throw new Error(err.message)
    } finally {
      client.destroy()
    }
  }

  private async auth(code: string): Promise<void> {
    // 配对码只兑换一次，重连使用刷新凭据，避免重复创建设备。
    const device = this.secrets.device
    const data = JSON.stringify({ token: code, device: { deviceId: device?.deviceId,
      // 新配对设备使用上架名称，保留原设备标识。
      deviceSecret: device?.deviceSecret, clientType: 'web-client', proposedName: 'Macro Panel · HarmonyOS',
      platform: 'HarmonyOS', formFactor: 'phone' } as Enrollment })
    if (!code && !this.secrets.cookie) throw new Error('首次连接请输入电脑端六位配对码')
    const response = JSON.parse(await this.api(code ? 'auth/device-enrollment/redeem' : 'auth/refresh',
      code ? data : '{}', true)) as Auth
    if (!response.accessToken) throw new Error('主机未返回有效授权')
    this.token = response.accessToken
    if (response.device?.deviceSecret) this.secrets.device = response.device
    await save(this.base, this.secrets)
    if (this.closed) return
    // 访问令牌仅驻留内存，提前续期，失败后由连接层统一收尾。
    this.refreshTimer = setTimeout(() => {
      this.auth('').catch(() => this.onLost('会话过期，请重新连接'))
    }, Math.max(10, (response.expiresInSeconds || 900) - 60) * 1000)
  }

  async load(profileId?: string): Promise<void> {
    // 在首次等待前记录加载顺序。
    const version = ++this.loadVersion
    // 优先使用主机为该设备分配的配置，文件夹网格可继承配置尺寸。
    const profiles = (JSON.parse(await this.api('profiles')) as Profiles).profiles
    // 普通刷新保留用户选择，首次连接才使用设备启动配置。
    const profile = selectProfile(profiles, profileId, this.profile?.id, this.secrets.device?.startupProfileId)
    if (!profile) throw new Error('请在电脑端创建配置')
    const reply = JSON.parse(await this.api('folders?profileId=' + encodeURIComponent(profile.id))) as Folders
    // 两个请求都成功后再一起提交，失败时保留原面板。
    if (version !== this.loadVersion) return
    this.profiles = profiles
    this.profile = profile
    this.folders = reply.folders
  }

  async connect(code: string, clientId: string): Promise<void> {
    // 在授权完成后才申请短期票据，等待 welcome 后注册客户端。
    this.secrets = await stored(this.base)
    if (this.closed) return
    await this.auth(code)
    if (this.closed) return
    const ticket = JSON.parse(await this.api('ui-websocket/tickets', '{}')) as Ticket
    if (!ticket.value) throw new Error('未取得实时连接票据')
    await new Promise<void>((resolve, reject) => {
      const fail = (): void => {
        if (this.closed) return
        if (this.ready) this.onLost('连接中断')
        else reject(new Error('实时连接失败，请检查主机版本与网络'))
      }
      // 超时后不重放用户事件，待重连时重新打开组件会话。
      const heartbeat = (): void => {
        clearTimeout(this.watchdog)
        this.watchdog = setTimeout(fail, this.ready ? 90000 : 12000)
      }
      heartbeat()
      this.socket.on('open', () => {
        this.socket.send('{"protocolVersion":1,"kind":"hello"}').catch(fail)
      })
      this.socket.on('error', fail)
      this.socket.on('close', fail)
      this.socket.on('message', (err, raw) => {
        if (this.closed) return
        if (err || typeof raw !== 'string') { fail(); return }
        try {
          const frame = JSON.parse(raw) as Frame
          if (frame.protocolVersion !== 1) { fail(); return }
          if (frame.kind === 'welcome') {
            this.ready = true
            resolve()
          } else if (frame.kind === 'ping') {
            this.socket.send(JSON.stringify({ protocolVersion: 1, kind: 'pong', correlationId: frame.id })).catch(fail)
          } else if (frame.kind === 'message') {
            this.onMessage(frame.type ?? '', frame.payload ?? {})
          } else {
            // 丢弃超时请求的迟到响应。
            const key = frame.correlationId ?? ''
            const pending = this.waiting.get(key)
            if (pending) {
              clearTimeout(pending.timer)
              this.waiting.delete(key)
              if (frame.kind === 'response') pending.resolve(frame.payload ?? {})
              else pending.reject(new Error('主机拒绝请求'))
            }
          }
          heartbeat()
        } catch { fail() }
      })
      this.socket.connect(socketUrl(this.base, ticket.value), { protocol: 'macrodeck.ui.v1',
        header: { 'Origin': this.base } }).catch(fail)
    })
    await this.call('RegisterClient', [clientId])
    // 取请求往返中点，时间接口不可用时降级为本机时间。
    try {
      const start = Date.now()
      const sample = JSON.parse(await this.api('system/time')) as ClockSample
      if (Number.isFinite(sample.utcMs)) this.offsetMs = sample.utcMs - (start + Date.now()) / 2
    } catch { this.offsetMs = 0 }
    // 旧主机缺少语言包时仍然加载可用控件。
    try {
      this.dictionary = (JSON.parse(await this.api('localization')) as Catalog).translations ?? {}
    } catch { this.dictionary = {} }
    await this.load()
  }

  // 前台恢复探测可设置短超时，其他请求保持原值。
  call(type: string, payload: Object, timeoutMs: number = 10000): Promise<Body> {
    // 在发送前注册等待项，防止局域网快速响应先到达。
    return new Promise<Body>((resolve, reject) => {
      if (this.closed || !this.ready) { reject(new Error('已断开')); return }
      const id = String(++this.seq)
      const fail = (): void => {
        this.waiting.delete(id)
        reject(new Error('主机请求超时'))
      }
      this.waiting.set(id, { timer: setTimeout(fail, timeoutMs), resolve, reject })
      this.socket.send(request(id, type, payload)).catch(fail)
    })
  }

  close(): void {
    // 所有组件会话随连接一起释放，取消心跳和凭据续期。
    this.closed = true
    // 断开时立即清空受保护资源。
    this.pictures.clear()
    this.pictureOrder = []
    clearTimeout(this.refreshTimer)
    clearTimeout(this.watchdog)
    this.waiting.forEach(item => {
      clearTimeout(item.timer)
      item.reject(new Error('已断开'))
    })
    this.waiting.clear()
    this.token = ''
    this.socket.close().catch(() => {})
  }
}
