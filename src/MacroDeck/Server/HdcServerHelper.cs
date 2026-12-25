using System.Diagnostics;
using System.IO;
using Serilog;
using SuchByte.MacroDeck.StartupConfig;

namespace SuchByte.MacroDeck.Server;

/// <summary>
/// HDC 服务器辅助类，管理 HarmonyOS Device Connector 的设备连接。
/// 当 HarmonyOS 设备通过 USB 连接时，自动启动 Macro Deck 客户端应用
/// 并设置反向端口转发，使设备可以通过 localhost 访问 Macro Deck 服务器。
///
/// 与 <see cref="AdbServerHelper"/> 不同：hdc 没有 C# 客户端库，也没有实时设备
/// 监听命令，因此通过进程调用 hdc.exe 并轮询 "list targets -v" 来检测设备增减。
/// </summary>
public class HdcServerHelper
{
    private static readonly ILogger Logger = Log.ForContext(typeof(HdcServerHelper));

    /// <summary>HDC 工具文件夹名称</summary>
    private const string HdcFolderName = "HarmonyOS Device Connector";

    /// <summary>hdc 可执行文件路径</summary>
    private static readonly string HdcPath = Path.Combine(ApplicationPaths.MainDirectoryPath, HdcFolderName, "hdc.exe");

    /// <summary>HAP 客户端包名</summary>
    private const string BundleName = "com.tea4go.macrodeck";

    /// <summary>HAP 客户端入口 Ability 名称</summary>
    private const string AbilityName = "EntryAbility";

    /// <summary>设备轮询间隔</summary>
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

    /// <summary>轮询任务取消源</summary>
    private static CancellationTokenSource? _cancellationTokenSource;

    /// <summary>已处理（已建立转发）的 USB 设备序列号集合</summary>
    private static readonly HashSet<string> HandledSerials = new();

    /// <summary>
    /// 初始化 HDC 服务器。如果配置中启用了 HDC 且 hdc.exe 存在，
    /// 则启动后台轮询任务，监听 USB 设备连接/断开。
    /// </summary>
    public static Task Initialize()
    {
        if (!MacroDeck.Configuration.EnableHdcServer)
        {
            return Task.CompletedTask;
        }

        if (!File.Exists(HdcPath))
        {
            Logger.Warning("无法启动 HDC 服务：在 {HdcPath} 找不到 hdc.exe", HdcPath);
            return Task.CompletedTask;
        }

        Logger.Information("正在使用 {HdcPath} 启动 HDC 设备监听", HdcPath);

        _cancellationTokenSource = new CancellationTokenSource();
        _ = Task.Run(() => PollLoop(_cancellationTokenSource.Token));

        return Task.CompletedTask;
    }

    /// <summary>
    /// 停止 HDC 设备监听并关闭 hdc 后台服务。
    /// </summary>
    public static Task Stop()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource = null;

        try
        {
            RunHdc("kill");
        }
        catch (Exception ex)
        {
            Logger.Warning(ex, "关闭 hdc 后台服务失败");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 轮询循环：定期读取 USB 设备列表，对比上一轮，处理新增/消失的设备。
    /// </summary>
    private static async Task PollLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                var currentSerials = GetConnectedUsbSerials();

                // 处理新增设备
                foreach (var serial in currentSerials)
                {
                    if (HandledSerials.Add(serial))
                    {
                        OnDeviceConnected(serial);
                    }
                }

                // 处理消失设备（转发随设备断开自动失效，仅清理集合 + 记日志）
                HandledSerials.RemoveWhere(serial =>
                {
                    if (currentSerials.Contains(serial))
                    {
                        return false;
                    }

                    Logger.Information("HarmonyOS 设备 {Serial} 已断开连接", serial);
                    return true;
                });
            }
            catch (Exception ex)
            {
                Logger.Warning(ex, "HDC 设备轮询出错");
            }

            try
            {
                await Task.Delay(PollInterval, token);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }

    /// <summary>
    /// 通过 "hdc list targets -v" 获取当前已连接的 USB 设备序列号。
    /// 输出每行格式：serial &lt;空白&gt; USB/TCP &lt;空白&gt; Connected ...
    /// 仅取 "USB" 类型且 "Connected" 的设备，排除无线（TCP）设备。
    /// </summary>
    private static HashSet<string> GetConnectedUsbSerials()
    {
        var result = new HashSet<string>();
        var output = RunHdc("list targets -v");
        if (string.IsNullOrWhiteSpace(output))
        {
            return result;
        }

        foreach (var line in output.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0)
            {
                continue;
            }

            var columns = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            // 至少需要 serial、连接类型、连接状态三列
            if (columns.Length < 3)
            {
                continue;
            }

            if (columns[1].Equals("USB", StringComparison.OrdinalIgnoreCase) &&
                columns[2].Equals("Connected", StringComparison.OrdinalIgnoreCase))
            {
                result.Add(columns[0]);
            }
        }

        return result;
    }

    /// <summary>
    /// 设备连接处理：可选自动拉起 HAP 应用，并建立反向端口转发。
    /// </summary>
    private static void OnDeviceConnected(string serial)
    {
        Logger.Information("检测到 HarmonyOS USB 设备 {Serial}", serial);

        if (MacroDeck.Configuration.EnableHdcAutoStartApp)
        {
            StartMacroDeckClient(serial);
        }

        StartReverseForward(serial);
    }

    /// <summary>
    /// 在设备上启动 Macro Deck 客户端应用（aa start）。
    /// </summary>
    private static void StartMacroDeckClient(string serial)
    {
        try
        {
            RunHdc($"-t {serial} shell aa start -b {BundleName} -a {AbilityName}");
            Logger.Information("已在设备 {Serial} 上启动 Macro Deck 客户端", serial);
        }
        catch (Exception ex)
        {
            Logger.Warning(ex, "在设备 {Serial} 上启动 Macro Deck 客户端失败", serial);
        }
    }

    /// <summary>
    /// 在设备上设置反向端口转发（hdc rport）。
    /// 使设备可以通过 localhost:port 访问电脑上的 Macro Deck 服务器，
    /// 无需知道电脑的实际 IP 地址。
    /// 先清理可能存在的旧转发，避免状态不一致。
    /// </summary>
    private static void StartReverseForward(string serial)
    {
        var port = MacroDeck.Configuration.HostPort;
        try
        {
            // 先尝试清理旧转发（忽略失败）。
            // 注意：hdc 的 "fport rm" 需要两个独立参数（本地节点、远端节点），
            // 不能把 "tcp:port tcp:port" 用引号包成单个参数，否则匹配不到、删不掉。
            RunHdc($"-t {serial} fport rm tcp:{port} tcp:{port}");

            // 建立新的反向转发
            RunHdc($"-t {serial} rport tcp:{port} tcp:{port}");
            Logger.Information("已在设备 {Serial} 上启用反向端口转发 tcp:{Port}", serial, port);
        }
        catch (Exception ex)
        {
            Logger.Warning(ex, "无法在设备 {Serial} 上启用反向端口转发", serial);
        }
    }

    /// <summary>
    /// 调用 hdc.exe 执行命令，返回标准输出。
    /// 如果命令返回非零退出码，抛出异常。
    /// </summary>
    private static string RunHdc(string arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = HdcPath,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo);
        if (process is null)
        {
            throw new InvalidOperationException("无法启动 hdc.exe 进程");
        }

        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"hdc 命令失败（退出码 {process.ExitCode}）：{arguments}\n错误输出：{error}");
        }

        return output;
    }
}
