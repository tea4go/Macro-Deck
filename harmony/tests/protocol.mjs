// 图标标识和版本均不可改变请求目标。
import { imagePath } from '../entry/src/main/ets/pages/Protocol.ts'
assert.equal(imagePath('a/b?x', 'v&1'), '/api/ui/resources/a%2Fb%3Fx?v=v%261')
assert.equal(imagePath('..', ''), '')
assert.equal(imagePath('mic', ''), '/api/ui/resources/mic')
import assert from 'node:assert/strict'
// 主机未提供媒体进度时保留空白，收到播放快照后才显示时长。
assert.equal(timeLabel({type:'macrodeck.progress-text'},0),'')
assert.equal(timeLabel({type:'macrodeck.progress-text',properties:{format:'duration',
  value:{$progress:{positionMs:0,durationMs:125000,rate:0}}}},0),'2:05')
// 目录独立配色，空值不得继承上一级，透明度按 ArkUI 通道顺序换算。
import { panelColor, layoutKey, PageCache, mergeWidgets } from '../entry/src/main/ets/pages/Protocol.ts'
assert.equal(panelColor({id:'nested',parentId:'home'}), '')
for (const [backgroundColor, expected] of [
  ['#7d9184','#7d9184'], ['#abcdef80','#80abcdef'], ['#abc','#aabbcc'], ['#abc8','#88aabbcc'],
  ['rgba(97, 183, 128, 0.5)','#8061b780'], ['rgba(18,18,18,.6)','#99121212'],
  ['rgb(97 183 128 / 100%)','#ff61b780'], ['rgb(255,0,12)','#ff000c'], ['transparent','#00000000'],
  ['rgba(256,0,0,1)',''], ['rgba(0,0,0,2)',''], ['bad','']
]) assert.equal(panelColor({backgroundColor}), expected)
// 内容变化不销毁视图，坐标、尺寸和类型变化仅更新自己的视图键。
const tile = { id:'one', type:'ActionButton', positionX:0, positionY:0, width:1, height:1 }
// 更新位置不丢配置，批量更新和删除不影响未编辑的卡片。
const original = {...tile, data:'v1'}
const added = {...tile, id:'two'}
const moved = mergeWidgets([original], [{id:'one',positionX:2}, added], [])
assert.deepEqual(moved, [{...original,positionX:2}, added])
assert.deepEqual(mergeWidgets(moved, [], ['one']), [added])
// 快照只复用相同内容，旧页面和已变更的配置必须失效。
const pages = new PageCache()
for (const id of ['a','b','c','d']) pages.save(id, [original], [{id}])
assert.equal(pages.read('a', original), undefined)
assert.deepEqual(pages.read('b', moved[0]), {id:'b'})
assert.equal(pages.read('b', {...original,data:'v2'}), undefined)
assert.equal(pages.read('b', {...original,type:'Weather'}), undefined)
assert.equal(layoutKey(tile), layoutKey({...tile, data:'new'}))
for (const edit of [{positionX:1},{positionY:1},{height:2},{width:2},{type:'Weather'}]) {
  assert.notEqual(layoutKey(tile), layoutKey({...tile, ...edit}))
}
// 真机菜单应按父子关系排序，即使子目录先于父级返回。
import { folderRows, revealFolder, selectProfile } from '../entry/src/main/ets/pages/Protocol.ts'
const menuFolders = [
  {id:'three',parentId:'two'}, {id:'home'}, {id:'nav',parentId:'home'},
  {id:'two',parentId:'nav'}, {id:'other',parentId:'home'}
]
assert.deepEqual(folderRows(menuFolders, []).map(r => [r.folder.id,r.depth,r.branch]), [
  ['home',0,true], ['nav',1,true], ['two',2,true], ['three',3,false], ['other',1,false]
])
// 折叠隐藏整个子树，跳转只重新展开当前路径。
assert.deepEqual(folderRows(menuFolders, ['nav']).map(r => r.folder.id), ['home','nav','other'])
assert.deepEqual(revealFolder(menuFolders, ['home','nav','two','other'], 'three'), ['other'])
// 孤立目录和循环引用不能导致丢行、重复或死循环。
const malformed = [{id:'a',parentId:'b'},{id:'b',parentId:'a'},{id:'c',parentId:'missing'}]
assert.deepEqual(folderRows(malformed, []).map(r => r.folder.id), ['c','a','b'])
assert.deepEqual(revealFolder(malformed, ['a','b'], 'b'), [])
// 同名配置按标识切换，刷新保持选择，删除后回退。
const menuProfiles = [{id:'a',name:'同名'},{id:'b',name:'同名'}]
assert.equal(selectProfile(menuProfiles,'b','a','a').id,'b')
assert.equal(selectProfile(menuProfiles,undefined,'b','a').id,'b')
assert.equal(selectProfile(menuProfiles,undefined,undefined,'b').id,'b')
assert.equal(selectProfile(menuProfiles,'deleted').id,'a')
assert.equal(selectProfile([]),undefined)
// 直接验证生产布局器，覆盖真实计时节点的缺省值。
import { layout, cellSize, arc, timeLabel } from '../entry/src/main/ets/pages/Layout.ts'
// 使用可控时钟校验手势期间的同步策略。
import { SliderSync } from '../entry/src/main/ets/pages/SliderSync.ts'
import { readFileSync } from 'node:fs'
// 以纯函数校验原生消息，不依赖可用的电脑端或真实凭据。
import { endpoint, socketUrl, request, target, interaction, patchTree, control, labelOf } from '../entry/src/main/ets/pages/Protocol.ts'

// 固定本地时间验证跨午时角度、中文日期及秒数开关。
import { handAngles } from '../entry/src/main/ets/pages/Layout.ts'
const clockAt = new Date(2026,11,30,14,20,20).getTime()
assert.deepEqual(handAngles(clockAt),[70,122,120])
assert.equal(timeLabel({properties:{format:'date'}},clockAt),'12月30日周三')
assert.equal(timeLabel({properties:{format:'time',seconds:true}},clockAt),'14:20:20')
assert.equal(timeLabel({properties:{format:'time',seconds:false}},clockAt),'14:20')
// 主动断开、并发连接、前台探测和冷启动恢复。
import { resumeAction } from '../entry/src/main/ets/pages/Protocol.ts'
assert.equal(resumeAction(false,false,false),'skip')
assert.equal(resumeAction(true,true,false),'skip')
assert.equal(resumeAction(true,false,true),'check')
assert.equal(resumeAction(true,false,false),'connect')
const read = path => readFileSync(new URL(path, import.meta.url), 'utf8')
// 直接执行页面的事件派发逻辑，模拟 ArkUI 子组件传回不同的观察代理。
import { stripTypeScriptTypes } from 'node:module'
{
  const page = read('../entry/src/main/ets/pages/Index.ets')
  const emit = page.slice(page.indexOf('  private emit('), page.indexOf('  private side('))
  const Panel = new Function('target', 'touchDuration', 'interaction',
    stripTypeScriptTypes('class Panel {' + emit + '}') + ';return Panel')(target, touchDuration, interaction)
  const sent = []
  const card = { widget: { id: 'home' }, session: 'active', revision: 4,
    tree: { id: 'go', type: 'ui.button', properties: { events: ['press'] } } }
  const panel = Object.assign(new Panel(), { foreground: true, cards: [card],
    host: { call: async (name, body) => { sent.push([name, body]); return { accepted: true } } } })
  // 有效点击应送达一次，过期会话、错误组件和未收到首帧时都应拦截。
  panel.emit(new Proxy(card, {}), 'press', undefined, 'go')
  panel.emit({ ...card, session: 'old' }, 'press', undefined, 'go')
  panel.emit({ ...card, widget: { id: 'other' } }, 'press', undefined, 'go')
  card.revision = -1
  panel.emit(card, 'press', undefined, 'go')
  assert.deepEqual(sent, [['SendUiEvent', interaction('active', 4, 'go', 'press')]])
}
const app = JSON.parse(read('../AppScope/app.json5')).app
const module = JSON.parse(read('../entry/src/main/module.json5')).module
// 校验商店图标与启动器原图完全一致，避免误传构建后缩小的图片。
const icon = readFileSync(new URL('../store/Macro-Panel-1024.png', import.meta.url))
assert.equal(icon.subarray(0,8).toString('hex'), '89504e470d0a1a0a')
assert.equal(icon.readUInt32BE(16), 1024)
assert.equal(icon.readUInt32BE(20), 1024)
assert.ok(icon.length < 3000000)
assert.equal(app.icon, '$media:keypad')
assert.equal(module.abilities[0].icon, app.icon)
assert.equal(module.abilities[0].startWindowIcon, app.icon)
assert.ok(icon.equals(readFileSync(new URL('../AppScope/resources/base/media/keypad.png', import.meta.url))))
// 确保商店名与桌面名称一致。
assert.equal(JSON.parse(read('../AppScope/resources/base/element/string.json')).string.find(s=>s.name==='app_name').value,'Macro Panel')
const hdc = read('../../src/MacroDeck/Server/HdcServerHelper.cs')
assert.ok(hdc.includes('BundleName = "' + app.bundleName + '"'))
assert.ok(hdc.includes('AbilityName = "' + module.mainElement + '"'))
assert.deepEqual(module.deviceTypes, ['phone', 'tablet', '2in1'])
// 仅新增触摸震动权限；拖动不反馈，按键事件按主机声明区分。
import { touchDuration } from '../entry/src/main/ets/pages/Protocol.ts'
assert.deepEqual(module.requestPermissions, [{name: 'ohos.permission.INTERNET'}, {name: 'ohos.permission.VIBRATE'}])
for (const event of ['tap','press','double-press']) assert.equal(touchDuration(event,'ui.button'),15)
assert.equal(touchDuration('long-press','ui.button'),50)
assert.equal(touchDuration('change','ui.toggle'),15)
for (const event of ['change','drag','drag-end']) assert.equal(touchDuration(event,'ui.slider'),0)
// 复现真机按下、长按、松开、短按的分发顺序，仅统计有效事件。
for (const [events,expected] of [
  [['press-start'],[15]], [['press-end'],[15]], [['press-start','press-end'],[15,15]],
  [['long-press'],[50]], [['press'],[15]]
]) {
  const button={id:'test',type:'ui.button',properties:{events}}
  const pulses=['press-start','long-press','press-end','press'].filter(e=>target(button,e,'test'))
  assert.deepEqual(pulses.map(e=>touchDuration(e,button.type)),expected)
}

// 校验根地址与端口，拒绝错配加密选项、附带账号和自定义路径的地址。
assert.equal(endpoint('deck.local', false), 'http://deck.local:8193')
assert.equal(endpoint('deck.local', true), 'https://deck.local:8194')
assert.equal(endpoint('http://172.20.10.11:8193/', false), 'http://172.20.10.11:8193')
assert.equal(endpoint('https://host:9010', true), 'https://host:9010')
for (const bad of ['', 'host:0', 'a:b:c', 'host:8194', 'https://host', 'http://user@host', 'http://host/path', 'host:65536']) {
  assert.equal(endpoint(bad, false), '')
}
// 握手票据中的特殊字符不应被解析为其他查询参数。
assert.equal(socketUrl(endpoint('host', true), 'a+b&c='), 'wss://host:8194/ws/ui?ticket=a%2Bb%26c%3D')
assert.deepEqual(JSON.parse(request('1', 'RegisterClient', ['test'])), {
  protocolVersion: 1, kind: 'request', id: '1', type: 'RegisterClient', payload: ['test']
})
// 模拟禁用区域和普通控件，断言不会错误激活其他节点。
const root = {id:'root', type:'stack', children:[
  {id:'disabled', type:'group', properties:{modifiers:{disabled:true}}, children:[
    {id:'blocked',type:'button',properties:{events:['press']}}
  ]},
  {id:'action',type:'button',properties:{events:['press'],text:'开始'}},
  {id:'volume',type:'ui.slider',properties:{level:0.2,events:['adjust','change']}}
]}
// 3.1.2 的滑块类型和天气文案来自组件树，不直接显示外层类型名。
assert.equal(control(root.children,'slider').id,'volume')
assert.equal(labelOf(root.children[1],{}),'开始')
assert.equal(labelOf({properties:{text:{$localized:{scope:'weather',key:'empty'}}}}, {'weather:empty':'无位置'}),'无位置')
// 天气温度等带参数词条按主机模板替换，缺失参数和转义花括号保持官方行为。
assert.equal(labelOf({properties:{text:{$localized:{scope:'weather',key:'temp',arguments:{value:9}}}}}, {'weather:temp':'{value}°'}),'9°')
assert.equal(labelOf({properties:{text:{$localized:{scope:'w',key:'escaped'}}}}, {'w:escaped':'{{x}}'}),'{x}')
assert.equal(labelOf({properties:{text:{$localized:{scope:'w',key:'partial',arguments:{other:1}}}}}, {'w:partial':'{value}°'}),'{value}°')
// 嵌套本地化参数与 count 复数词条按官方规则递归展开。
assert.equal(labelOf({properties:{text:{$localized:{scope:'weather',key:'line',arguments:{
  value:{$localized:{scope:'weather',key:'temp',arguments:{value:5}}}}}}}},
  {'weather:line':'{value}','weather:temp':'{value}°'}),'5°')
assert.equal(labelOf({properties:{text:{$localized:{scope:'w',key:'items',arguments:{count:1}}}}},
  {'w:items.One':'{count} item','w:items.Other':'{count} items'}),'1 item')
assert.equal(labelOf({properties:{text:{$localized:{scope:'w',key:'items',arguments:{count:2}}}}},
  {'w:items.One':'{count} item','w:items.Other':'{count} items'}),'2 items')
assert.equal(target(root,'press').id,'action')
assert.equal(target(root,'press','blocked'),undefined)
assert.equal(target(root,'change','volume').id,'volume')
assert.equal(target(root,'long-press'),undefined)
assert.deepEqual(JSON.parse(request('2','SendUiEvent',interaction('s',4,'volume','change',0))).payload,
  [{sessionId:'s',revision:4,nodeId:'volume',name:'change',data:0}])
// 事件增量只更新对应版本，结构变化必须退回完整快照。
const patch = {fromRevision:4,toRevision:5,operations:[
  {op:'set-properties',nodeId:'volume',properties:{level:0.8}},
  {op:'set-properties',nodeId:'action',removedProperties:['text']}
]}
const next = patchTree(root,4,patch)
assert.equal(next.children[2].properties.level,0.8)
assert.equal(root.children[2].properties.level,0.2)
assert.equal(next.children[1].properties.text,undefined)
assert.equal(patchTree(root,3,patch),undefined)
assert.equal(patchTree(root,5,patch),undefined)
assert.equal(patchTree(root,4,{...patch,operations:[{op:'insert-node'}]}),undefined)
// 模拟计时器由普通读数切换到结束按钮，失败时原树不可被部分修改。
const structure = patchTree(root,4,{...patch,operations:[
  {op:'insert-node',parentId:'root',node:{id:'temp',type:'ui.text'}},
  {op:'move-node',nodeId:'temp',parentId:'root',index:0},
  {op:'replace-node',nodeId:'temp',node:{id:'done',type:'ui.button'}},
  {op:'remove-node',nodeId:'volume'}
]})
assert.deepEqual(structure.children.map(n=>n.id),['done','disabled','action'])
assert.equal(root.children[2].id,'volume')
assert.equal(patchTree(root,4,{...patch,operations:[{op:'move-node',nodeId:'disabled',parentId:'blocked'}]}),undefined)
assert.equal(patchTree(root,4,{...patch,operations:[{op:'insert-node',parentId:'root',node:root.children[1]}]}),undefined)
assert.equal(patchTree(root,4,{...patch,operations:[{op:'set-properties',nodeId:'missing'}]}),undefined)
// 模拟每秒一百次移动，预览最多每秒二十次，期间的回显不改变手指位置。
const sync = new SliderSync()
sync.begin()
const sent = []
for (let ms = 0; ms < 1000; ms += 10) {
  if (sync.preview(ms / 1000, ms)) sent.push(ms)
  assert.equal(sync.accept(0.1), false)
}
assert.equal(sent.length, 20)
assert.ok(sent.every((time, index) => time === index * 50))
// 松手时立即补齐最终值，忽略过期预览；确认后允许其他设备更新。
assert.equal(sync.finish(0.99), true)
assert.equal(sync.accept(0.95), false)
assert.equal(sync.accept(0.99), true)
assert.equal(sync.accept(0.42), true)
// 相同档位不重复提交预览，取消后不再产生拖动事件。
sync.begin()
assert.equal(sync.preview(0, 1100), true)
assert.equal(sync.preview(0, 1200), false)
assert.equal(sync.finish(0), false)
sync.reset()
assert.equal(sync.accept(0.25), true)
assert.equal(sync.preview(0.5, 1400), false)
// 手机、平板和桌面窗口等比展示整张网格，过窄时保留触摸下限。
for (const [w,h] of [[410,800],[760,390],[1024,768],[1600,900]]) {
  const size = cellSize(w,h,5,3,7)
  assert.ok(size*5+28 <= w && size*3+14 <= h)
}
assert.equal(cellSize(200,300,10,6,7),46)
// 运行时省略 rate；暂停和剩余时长由主机锚点计算。
const anchor = '2026-12-25T07:00:00Z'
const now = Date.parse(anchor)
const timer = {id:'t',type:'macrodeck.progress-text',properties:{
  format:'elapsed',value:{$progress:{positionMs:9408,anchor}},size:{basis:0.19}
}}
assert.equal(timeLabel(timer,now+2000),'0:11')
timer.properties.value.$progress.rate=0
assert.equal(timeLabel(timer,now+60000),'0:09')
timer.properties.format='remaining'
timer.properties.value.$progress={positionMs:0,durationMs:1999,anchor}
assert.equal(timeLabel(timer,now),'0:01')
assert.equal(timeLabel(timer,now+3000),'0:00')
// 装饰在下，命中区域在上，圆环从十二点开始并保持比例。
const ring = {id:'g',type:'ui.gauge',properties:{startAngle:0,endAngle:360,thickness:{basis:0.1}}}
// 回归真机按钮的容器图片，确保文本和手势不被遮挡。
// 覆盖长中文、显式换行和主机指定单行的按钮。
import { textLines } from '../entry/src/main/ets/pages/Layout.ts'
for (const text of ['非常长的按钮文字用于测试缩放与截断','第一行\n第二行']) {
  const caption = {id:'label',type:'ui.text',properties:{wrap:true,text,size:{basis:0.14}}}
  const button = {id:'button',type:'ui.button',properties:{justify:'center',padding:{basis:0.1}},children:[caption]}
  assert.equal(layout(button,100,100)[0].box.h,80)
  assert.ok(textLines(caption)>=4)
  // 真实主机可能在文字外加一层容器。
  assert.equal(layout({...button,children:[{id:'layer',type:'ui.layer',children:[caption]}]},100,100)[0].box.h,80)
  caption.properties.maxLines=1
  assert.equal(textLines(caption),1)
  assert.ok(layout(button,100,100)[0].box.h<20)
}
const artwork = layout({id:'mic',type:'ui.button',properties:{background:'#17569B',events:['press'],source:{resourceId:'mic'}},
  children:[{id:'caption',type:'ui.text',properties:{text:'mic'}}]},79,79)
// 最终布局会将触控层统一置顶。
assert.deepEqual(artwork.map(p=>p.kind),['surface','ui.image','ui.text','hit'])
assert.equal(artwork[1].box.w,79)
assert.equal(artwork[1].disabled,true)
const rendered = layout({id:'r',type:'ui.layer',properties:{events:['press']},children:[ring,timer]},100,100)
assert.deepEqual(rendered.map(p=>p.kind),['ui.gauge','macrodeck.progress-text','hit'])
const points = arc(rendered[0],0.25)
assert.deepEqual(points[0],[50,5])
assert.equal(points.at(-1)[0],95)
// 结束态是带两个文本子项的按钮，不能叠放文字。
const finished = layout({id:'b',type:'ui.button',properties:{justify:'center',gap:{basis:0.03}},
  children:[timer,{id:'hint',type:'ui.text',properties:{maxLines:2}}]},100,100)
assert.ok(finished[0].box.y+finished[0].box.h < finished[1].box.y)
// 自定义组件按节点类型排版，嵌套网格和禁用区域不依赖业务名称。
const grid = layout({id:'grid',type:'ui.grid',properties:{columns:2,modifiers:{disabled:true}},
  children:[{id:'s',type:'ui.slider'},{id:'a',type:'ui.text'}]},160,80)
assert.equal(grid[0].box.x,80)
assert.equal(grid[1].disabled,true)
console.log('原生协议、三端网格、滑块同步、递归布局和计时校验通过')
