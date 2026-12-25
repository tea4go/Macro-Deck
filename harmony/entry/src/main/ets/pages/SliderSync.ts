// 只对网络预览限速，原生滑块始终直接使用手指位置。
export class SliderSync {
  private lastTime: number = -Infinity
  private lastValue: number = -1
  private active: boolean = false
  private pending: number = -1

  begin(): void {
    // 新手势覆盖上一次提交的回显保护，但保留跨手势发送间隔。
    this.active = true
    this.pending = -1
  }

  preview(value: number, now: number): boolean {
    // 丢弃高频中间帧，无队列也就不会在松手后补发旧位置。
    if (!this.active || value === this.lastValue || now - this.lastTime < 50) return false
    this.lastTime = now
    this.lastValue = value
    return true
  }

  finish(value: number): boolean {
    // 最终值不等节流窗口，已经预览过的相同位置无需重复发送 adjust。
    this.active = false
    this.pending = value
    const changed = this.lastValue !== value
    this.lastValue = -1
    return changed
  }

  accept(remote: number): boolean {
    // 按住时不接受回传；松手后等待同一档位确认或由界面超时校准。
    if (this.active || (this.pending >= 0 && Math.abs(remote - this.pending) > 0.005)) return false
    this.pending = -1
    return true
  }

  reset(): void {
    // 取消和组件卸载都不能留下待提交事件。
    this.active = false
    this.pending = -1
    this.lastValue = -1
  }
}
