using H.InputSimulator;
using System.Threading;
using System.Windows.Forms;

namespace SuchByte.MacroDeck.Server;

internal static class TextInjectionHelper
{
    private static readonly InputSimulator Simulator = new();

    // 与插件 WriteTextAction 相同的方式：TextEntry 逐字模拟键盘输入
    public static void TypeText(string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        Simulator.Keyboard.TextEntry(text);
    }

    // 写入剪贴板后发送 Ctrl+V；Clipboard 需在 STA 线程执行
    public static void PasteText(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        var thread = new Thread(() =>
        {
            Clipboard.SetText(text);
            SendKeys.SendWait("^v");
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
    }
}
