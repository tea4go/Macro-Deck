using System.Runtime.InteropServices;
using SuchByte.MacroDeck.GUI.CustomControls;
using Serilog;
using SuchByte.MacroDeck.GUI.CustomControls.ExtensionStoreDownloader;
using SuchByte.MacroDeck.Language;
using SuchByte.MacroDeck.Models;
using SuchByte.MacroDeck.Plugins;
using SuchByte.MacroDeck.Utils;

namespace SuchByte.MacroDeck.GUI.Dialogs;

public partial class ExtensionStoreDownloader : DialogForm
{
    private static readonly ILogger Logger = Log.ForContext(typeof(ExtensionStoreDownloader));

    private int _pluginsToInstall;
    private int _pluginsInstalled;
    private int _pluginsFailed;

    private List<ExtensionStoreDownloaderPackageInfoModel> _packageIds;

    private Size _originalClientSize;


    public ExtensionStoreDownloader(List<ExtensionStoreDownloaderPackageInfoModel> packageIds)
    {
        Owner = MacroDeck.MainWindow;
        _packageIds = packageIds;
        InitializeComponent();
        SetCloseIconVisible(false);
        btnDone.Text = LanguageManager.Strings.Done;

        FormClosing += ExtensionStoreDownloader_FormClosing;
    }

    private void ExtensionStoreDownloader_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!e.Cancel)
        {
            PUtils.SetNativeEnabled(Owner.Handle, true);
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_originalClientSize.IsEmpty) _originalClientSize = ClientSize;
        LayoutHelper.AdjustAllLabelHeights(this);
        LayoutHelper.AdjustFormToFitControls(this, _originalClientSize);
    }

    public void DownloadAndInstall()
    {
        _pluginsToInstall = _packageIds.Count;

        Invoke(new Action(() =>
            lblPackagesToDownload.Text = string.Format(LanguageManager.Strings.DownloadingAndInstallingXPackages,
                _pluginsToInstall)));
        foreach (var packageInfo in _packageIds)
        {
            var extensionStoreDownloaderItem = new ExtensionStoreDownloaderItem(packageInfo);
            extensionStoreDownloaderItem.OnInstallationCompleted += (sender, e) =>
            {
                _pluginsInstalled++;
                if (sender is ExtensionStoreDownloaderItem completedItem && completedItem.Failed)
                {
                    _pluginsFailed++;
                }

                if (_pluginsInstalled == _pluginsToInstall)
                {
                    var succeeded = _pluginsToInstall - _pluginsFailed;
                    Invoke(() =>
                    {
                        // 有失败项时如实汇报，不再一律显示"全部完成"
                        lblPackagesToDownload.Text = _pluginsFailed > 0
                            ? $"{LanguageManager.Strings.Error}: {_pluginsFailed} / {_pluginsToInstall}"
                            : string.Format(LanguageManager.Strings.InstallationOfXPackagesDone, _pluginsToInstall);
                        btnDone.Visible = true;
                    });
                    Logger.Information(
                        "*** 扩展包安装结束：成功 {Succeeded} 个，失败 {Failed} 个 ***",
                        succeeded, _pluginsFailed);
                }
            };
            Invoke(() => downloadList.Controls.Add(extensionStoreDownloaderItem));
        }
    }

    private void ExtensionStoreDownloader_Load(object sender, EventArgs e)
    {
        CenterToScreen();
        PUtils.SetNativeEnabled(Owner.Handle, false);
        Task.Run(DownloadAndInstall);
    }

    private void BtnDone_Click(object sender, EventArgs e)
    {
        if (PluginManager.UpdatedPlugins.Count > 0)
        {
            MacroDeck.RequestRestart();
        }

        Close();
    }
}

internal class PUtils
{
    private const int GWL_STYLE = -16;
    private const int WS_DISABLED = 0x08000000;


    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);


    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);


    public static void SetNativeEnabled(IntPtr hWnd, bool enabled)
    {
        SetWindowLong(hWnd, GWL_STYLE, (GetWindowLong(hWnd, GWL_STYLE) & ~WS_DISABLED) | (enabled ? 0 : WS_DISABLED));
    }
}
