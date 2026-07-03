using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using SuchByte.MacroDeck.DataTypes.FileDownloader;
using SuchByte.MacroDeck.ExtensionStore;
using Serilog;
using SuchByte.MacroDeck.Icons;
using SuchByte.MacroDeck.Language;
using SuchByte.MacroDeck.Models;
using SuchByte.MacroDeck.Plugins;
using SuchByte.MacroDeck.StartupConfig;
using SuchByte.MacroDeck.Utils;

namespace SuchByte.MacroDeck.GUI.CustomControls.ExtensionStoreDownloader;

public partial class ExtensionStoreDownloaderItem : RoundedUserControl
{
    private static readonly ILogger Logger = Log.ForContext(typeof(ExtensionStoreDownloaderItem));

    public ExtensionStoreDownloaderPackageInfoModel PackageInfo { get; }

    public ApiV2Extension ApiV2Extension { get; private set; }

    /// <summary>本次安装是否失败（下载失败、校验失败、安装失败或被取消都视为失败）</summary>
    public bool Failed { get; private set; }

    /// <summary>是否已经通知过一次完成事件。用于让 Cancel/Finished 幂等，避免上层双计数</summary>
    private bool _completed;

    public event EventHandler OnInstallationCompleted;

    private CancellationTokenSource _cancellationTokenSource = new();

    private string _destinationFileName = "";

    public ExtensionStoreDownloaderItem(
        ExtensionStoreDownloaderPackageInfoModel extensionStoreDownloaderPackageInfoModel)
    {
        InitializeComponent();
        PackageInfo = extensionStoreDownloaderPackageInfoModel;
    }

    private async void ExtensionStoreDownloaderItem_Load(object sender, EventArgs e)
    {
        try
        {
            await DownloadAndInstallPackage();
        }
        catch (OperationCanceledException)
        {
            // 用户按 Abort 或外部调用 Cancel() 会取消 token，正在飞的请求抛出取消异常属于预期。
            // Cancel() 内部已经更新 UI 并触发完成事件，这里再走一次 Cancel() 会双触发上层计数。
        }
        catch (Exception ex)
        {
            Logger.Error(ex.Message);
            Invoke(() => { lblStatus.Text = LanguageManager.Strings.Error; });
            Cancel();
        }
    }

    public void Cancel()
    {
        if (_completed) return;
        _completed = true;

        _cancellationTokenSource.Cancel();
        Invoke(() =>
        {
            lblStatus.Text = LanguageManager.Strings.Cancelled;
            progressBar.Visible = false;
            btnAbort.Visible = false;
        });

        Failed = true;
        OnInstallationCompleted?.Invoke(this, EventArgs.Empty);
    }

    private async Task DownloadAndInstallPackage()
    {
        var cancellationToken = _cancellationTokenSource.Token;
        Invoke(() => { lblStatus.Text = LanguageManager.Strings.Preparing; });

        var extensionUrl = $"{Constants.ExtensionStoreApiBaseUrl}/rest/v2/extensions/{PackageInfo.PackageId}" +
            $"?apiVersion={MacroDeck.PluginApiVersion}" +
            $"&macroDeckVersion={MacroDeck.Version}";
        var fileUrl = $"{Constants.ExtensionStoreApiBaseUrl}/rest/v2/files/{PackageInfo.PackageId}" +
            $"?apiVersion={MacroDeck.PluginApiVersion}" +
            $"&macroDeckVersion={MacroDeck.Version}";

        Logger.Information("开始安装扩展 {PackageId}", PackageInfo.PackageId);
        Logger.Information("  查询文件版本 URL：{FileUrl}", fileUrl);
        Logger.Information("  查询扩展信息 URL：{ExtensionUrl}", extensionUrl);

        using var httpClient = new HttpClient();
        var file = await httpClient.GetFromJsonAsync<ApiV2ExtensionFile>(fileUrl, cancellationToken);
        if (file == null)
        {
            // 之前只设置文本就返回，会导致下载器无法收到 OnInstallationCompleted，卡在等待状态
            Logger.Error("从扩展商店获取 {PackageId} 的文件信息失败：响应为空", PackageInfo.PackageId);
            Finished(error: true);
            return;
        }

        var downloadUrl = $"{Constants.ExtensionStoreApiBaseUrl}/rest/v2/files/download/{PackageInfo.PackageId}" +
            $"?fileVersion={file.Version}";
        var iconUrl = $"{Constants.ExtensionStoreApiBaseUrl}/rest/v2/extensions/icon/{PackageInfo.PackageId}";

        Logger.Information("  下载扩展包 URL：{DownloadUrl}", downloadUrl);
        Logger.Information("  下载图标 URL：{IconUrl}", iconUrl);

        ApiV2Extension = await httpClient.GetFromJsonAsync<ApiV2Extension>(extensionUrl, cancellationToken) ??
            throw new InvalidOperationException();

        _destinationFileName = Path.Combine(ApplicationPaths.TempDirectoryPath, $"{ApiV2Extension.PackageId}.zip");

        using var iconStream = await FileDownloader.DownloadImageAsync(iconUrl, CancellationToken.None);
        var icon = Image.FromStream(iconStream);

        Invoke(() =>
        {
            extensionIcon.BackgroundImage = icon;
            lblPackageName.Text = string.Format(LanguageManager.Strings.ExtensionStoreDownloaderPackageIdVersion,
                PackageInfo.PackageId,
                "latest");
        });

        await FileDownloader.DownloadFileAsync(downloadUrl,
            _destinationFileName,
            new Progress<DownloadProgressInfo>(UpdateProgress),
            cancellationToken);

        Invoke(() =>
        {
            progressBar.Visible = false;
            lblStatus.Text = LanguageManager.Strings.Installing;
        });

        await Install(file.FileHash, cancellationToken);
    }

    private void UpdateProgress(DownloadProgressInfo progressInfo)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<DownloadProgressInfo>(UpdateProgress), progressInfo);
            return;
        }

        progressBar.Visible = true;
        lblStatus.Text =
            $@"{progressInfo.DownloadedBytes / (1024.0 * 1024.0):0.00} MB " +
            $@"/ {progressInfo.TotalBytes / (1024.0 * 1024.0):0.00} MB " +
            $@"@ {progressInfo.DownloadSpeed / (1024.0 * 1024.0):0.00} MB/s";
        progressBar.Progress = (int)(progressInfo.DownloadedBytes * 100L / progressInfo.TotalBytes);
    }

    private async Task Install(string expectedFileHash, CancellationToken cancellationToken)
    {
        if (!File.Exists(_destinationFileName))
        {
            Logger.Error(
                $"下载 {ApiV2Extension.Name} 失败：找不到 {ApiV2Extension.PackageId ?? "unknown.zip"}");
            Finished(error: true);
            return;
        }

        var hash = await Sha256Utils.CalculateSha256Hash(_destinationFileName);
        if (!expectedFileHash.Equals(hash))
        {
            Logger.Error($"{ApiV2Extension.Name} 的校验和不匹配！" +
                Environment.NewLine +
                $"服务器校验和：{expectedFileHash}" +
                Environment.NewLine +
                $"已下载文件的校验和：{hash}");
            Finished(error: true);
            return;
        }

        Logger.Information($"开始安装 {ApiV2Extension.Name}（最新版本）");


        ExtensionManifestModel extensionManifestModel;
        try
        {
            extensionManifestModel = ExtensionManifestModel.FromZipFilePath(_destinationFileName) ??
                throw new InvalidOperationException();
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "反序列化扩展 {ExtensionName} 的清单时发生错误", ApiV2Extension.Name);
            Finished(error: true);
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        switch (extensionManifestModel.Type)
        {
            case ExtensionType.Plugin:
                try
                {
                    PluginManager.InstallPluginFromZip(_destinationFileName);
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "安装扩展 {ExtensionName} 时发生错误", ApiV2Extension.Name);
                    Finished(error: true);
                    return;
                }

                break;
            case ExtensionType.IconPack:
                try
                {
                    IconManager.InstallIconPackZip(_destinationFileName, true);
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "安装扩展 {ExtensionName} 时发生错误", ApiV2Extension.Name);
                    Finished(error: true);
                    return;
                }

                break;
        }

        try
        {
            if (Directory.Exists(
                Path.Combine(ApplicationPaths.TempDirectoryPath, ApiV2Extension.PackageId ?? "unknown")))
            {
                Directory.Delete(
                    Path.Combine(ApplicationPaths.TempDirectoryPath, ApiV2Extension.PackageId ?? "unknown"),
                    true);
            }

            if (File.Exists(_destinationFileName))
            {
                File.Delete(_destinationFileName);
            }
        }
        catch
        {
        }

        Finished();
    }

    private void Finished(bool error = false)
    {
        if (_completed) return;
        _completed = true;

        Failed = error;
        Invoke(() =>
        {
            btnAbort.Visible = false;
            lblStatus.Text = error ? LanguageManager.Strings.Error : LanguageManager.Strings.Completed;
        });
        OnInstallationCompleted?.Invoke(this, EventArgs.Empty);
    }

    private void BtnAbort_Click(object sender, EventArgs e)
    {
        Cancel();
    }
}
