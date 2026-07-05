using WindowsInput;
using System.Threading;
using System.Windows.Forms;

namespace SuchByte.MacroDeck.Server;

internal static class TextInjectionHelper
{
    private static readonly InputSimulator Simulator = new();

    // 与插件 WriteTextAction 相同：TextEntry 逐字模拟键盘输入
    public static void TypeText(string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        Simulator.Keyboard.TextEntry(text);
    }

    // 写入剪贴板 + Ctrl+V 注入激活窗口；Clipboard 需在 STA 线程执行，带重试
    public static void PasteText(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        Exception? lastEx = null;
        for (int i = 0; i < 5; i++)
        {
            try
            {
                var thread = new Thread(() => Clipboard.SetText(text));
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
                thread.Join();
                lastEx = null;
                break;
            }
            catch (Exception ex)
            {
                lastEx = ex;
                Thread.Sleep(100);
            }
        }

        if (lastEx != null) throw lastEx;

        Simulator.Keyboard.KeyDown(VirtualKeyCode.CONTROL);
        Simulator.Keyboard.KeyPress(VirtualKeyCode.VK_V);
        Simulator.Keyboard.KeyUp(VirtualKeyCode.CONTROL);
    }
}
