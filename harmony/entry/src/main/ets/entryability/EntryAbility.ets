// 跟随系统变化，不固定应用的亮暗模式。
import { UIAbility, ConfigurationConstant } from '@kit.AbilityKit'
import { window } from '@kit.ArkUI'

export default class EntryAbility extends UIAbility {
  onWindowStageCreate(stage: window.WindowStage): void {
    try {
      // 页面加载前解除应用级配色覆盖。
      this.context.getApplicationContext().setColorMode(ConfigurationConstant.ColorMode.COLOR_MODE_NOT_SET)
      stage.loadContent('pages/Index').catch(() => console.error('Page load failed'))
    } catch {
      console.error('Window initialization failed')
    }
  }
}

