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

    // 优先用剪贴板 + Ctrl+V 注入，剪贴板不可用时自动回退到逐字键盘输入
    public static void PasteText(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        bool clipboardSet = false;
        for (int i = 0; i < 5 && !clipboardSet; i++)
        {
            if (i > 0) Thread.Sleep(150);

            Exception? threadEx = null;
            var thread = new Thread(() =>
            {
                try { Clipboard.SetText(text); }
                catch (Exception ex) { threadEx = ex; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            clipboardSet = threadEx == null;
        }

        if (clipboardSet)
        {
            Simulator.Keyboard.KeyDown(VirtualKeyCode.CONTROL);
            Simulator.Keyboard.KeyPress(VirtualKeyCode.VK_V);
            Simulator.Keyboard.KeyUp(VirtualKeyCode.CONTROL);
        }
        else
        {
            // 剪贴板不可用，回退到逐字键盘模拟
            Simulator.Keyboard.TextEntry(text);
        }
    }
}
