using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Serilog;
using SuchByte.MacroDeck.Notifications;

namespace SuchByte.MacroDeck.Server;

/// <summary>
/// 文件接收助手。
/// 管理来自客户端的分块文件传输（BEGIN/CHUNK/END），
/// 将接收到的文件保存到当前用户的“文档”目录。
/// 每个传输由客户端生成的 TransferId 唯一标识，允许多个传输并发进行。
/// </summary>
public static class FileReceiveHelper
{
    private static readonly ILogger Logger = Log.ForContext(typeof(FileReceiveHelper));

    /// <summary>进行中的传输：TransferId -> 传输上下文。</summary>
    private static readonly ConcurrentDictionary<string, TransferContext> Transfers = new();

    /// <summary>单个传输的上下文，持有打开的写入流与目标路径。</summary>
    private sealed class TransferContext
    {
        public required FileStream Stream { get; init; }
        public required string FilePath { get; init; }
        public long BytesWritten { get; set; }
    }

    /// <summary>
    /// 接收文件保存目录（幂等创建）。
    /// 优先使用配置项 FileReceive.SaveDirectory；为空或创建失败时回退到当前用户的“文档”目录。
    /// </summary>
    public static string GetReceivedFilesDirectory()
    {
        var configured = SuchByte.MacroDeck.MacroDeck.Configuration.FileReceiveSaveDirectory;
        if (!string.IsNullOrWhiteSpace(configured))
        {
            try
            {
                Directory.CreateDirectory(configured);
                return configured;
            }
            catch (Exception ex)
            {
                Logger.Warning(ex, "配置的接收目录不可用，回退到文档目录：{Dir}", configured);
            }
        }

        var fallback = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        Directory.CreateDirectory(fallback);
        return fallback;
    }

    /// <summary>
    /// 在目标目录中生成不冲突的完整路径。若文件已存在则追加 " (1)"、" (2)" …（保留扩展名）。
    /// </summary>
    private static string GetNonConflictingPath(string directory, string fileName)
    {
        var candidate = Path.Combine(directory, fileName);
        if (!File.Exists(candidate))
        {
            return candidate;
        }

        var nameNoExt = Path.GetFileNameWithoutExtension(fileName);
        var ext = Path.GetExtension(fileName);
        for (var i = 1; ; i++)
        {
            candidate = Path.Combine(directory, $"{nameNoExt} ({i}){ext}");
            if (!File.Exists(candidate))
            {
                return candidate;
            }
        }
    }

    /// <summary>
    /// 开始一次文件传输。创建目标文件并打开写入流。
    /// </summary>
    /// <param name="transferId">客户端生成的传输唯一标识。</param>
    /// <param name="fileName">原始文件名（会被安全化，去除路径分量防止目录遍历）。</param>
    /// <param name="fileSize">文件总字节数（仅用于日志/进度，可为 0）。</param>
    public static void Begin(string transferId, string? fileName, long fileSize)
    {
        if (string.IsNullOrEmpty(transferId))
        {
            Logger.Warning("SEND_FILE_BEGIN 缺少 TransferId，已忽略");
            return;
        }

        try
        {
            var dir = GetReceivedFilesDirectory();

            // 文件名安全化：去掉任何路径分量，防止目录遍历
            var safeName = Path.GetFileName(fileName ?? string.Empty);
            if (string.IsNullOrWhiteSpace(safeName))
            {
                safeName = $"received_{DateTime.Now:yyyyMMdd_HHmmss}";
            }

            var filePath = GetNonConflictingPath(dir, safeName);
            var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);

            var ctx = new TransferContext { Stream = stream, FilePath = filePath };
            // 若同一 TransferId 已存在（异常重发），先清理旧的
            if (Transfers.TryRemove(transferId, out var old))
            {
                SafeAbort(old);
            }
            Transfers[transferId] = ctx;

            Logger.Information("开始接收文件：{FilePath}（大小 {FileSize} 字节，TransferId={TransferId}）",
                filePath, fileSize, transferId);

            NotificationManager.SystemNotification("开始接收文件",
                $"正在接收：{Path.GetFileName(filePath)}", showBalloonTip: true);
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "SEND_FILE_BEGIN 处理失败，TransferId={TransferId}", transferId);
        }
    }

    /// <summary>
    /// 写入一个数据块。base64 解码后追加到目标文件。字典中无此 TransferId 则忽略。
    /// </summary>
    public static void Chunk(string transferId, string? base64Data)
    {
        if (string.IsNullOrEmpty(transferId) || string.IsNullOrEmpty(base64Data))
        {
            return;
        }

        if (!Transfers.TryGetValue(transferId, out var ctx))
        {
            Logger.Warning("SEND_FILE_CHUNK 未找到进行中的传输，TransferId={TransferId}，已忽略", transferId);
            return;
        }

        try
        {
            var bytes = Convert.FromBase64String(base64Data);
            ctx.Stream.Write(bytes, 0, bytes.Length);
            ctx.BytesWritten += bytes.Length;
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "SEND_FILE_CHUNK 写入失败，TransferId={TransferId}，中止该传输", transferId);
            if (Transfers.TryRemove(transferId, out var failed))
            {
                SafeAbort(failed);
            }
        }
    }

    /// <summary>
    /// 结束一次文件传输。刷新并关闭写入流，从字典移除，记录保存路径。
    /// </summary>
    /// <returns>是否成功完成（流正常关闭）。未找到传输或关闭失败返回 false。</returns>
    public static bool End(string transferId)
    {
        if (string.IsNullOrEmpty(transferId))
        {
            return false;
        }

        if (!Transfers.TryRemove(transferId, out var ctx))
        {
            Logger.Warning("SEND_FILE_END 未找到进行中的传输，TransferId={TransferId}", transferId);
            return false;
        }

        try
        {
            ctx.Stream.Flush();
            ctx.Stream.Close();
            Logger.Information("文件接收完成：{FilePath}（共 {Bytes} 字节，TransferId={TransferId}）",
                ctx.FilePath, ctx.BytesWritten, transferId);

            NotificationManager.SystemNotification("文件接收完成",
                $"已保存：{Path.GetFileName(ctx.FilePath)}", showBalloonTip: true);

            // 图片文件接收完成后，将保存的完整本地路径复制到剪贴板，便于直接粘贴引用
            if (IsImageFile(ctx.FilePath))
            {
                CopyPathToClipboard(ctx.FilePath);
            }
            return true;
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "SEND_FILE_END 关闭失败，TransferId={TransferId}", transferId);
            return false;
        }
    }

    /// <summary>按扩展名判断是否为常见图片文件。</summary>
    private static bool IsImageFile(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        return ext is ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp" or ".tiff" or ".ico" or ".svg";
    }

    /// <summary>在 STA 线程上将文本复制到剪贴板（带少量重试），供接收线程调用。</summary>
    private static void CopyPathToClipboard(string path)
    {
        for (var i = 0; i < 5; i++)
        {
            if (i > 0) Thread.Sleep(150);

            Exception? threadEx = null;
            var thread = new Thread(() =>
            {
                try { Clipboard.SetText(path); }
                catch (Exception ex) { threadEx = ex; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            if (threadEx == null)
            {
                Logger.Information("图片路径已复制到剪贴板：{FilePath}", path);
                return;
            }
        }

        Logger.Warning("图片路径复制到剪贴板失败：{FilePath}", path);
    }

    /// <summary>中止一个传输：关闭流并删除半成品文件。</summary>
    private static void SafeAbort(TransferContext ctx)
    {
        try
        {
            ctx.Stream.Close();
        }
        catch (Exception ex)
        {
            Logger.Warning(ex, "中止传输时关闭流失败：{FilePath}", ctx.FilePath);
        }

        try
        {
            if (File.Exists(ctx.FilePath))
            {
                File.Delete(ctx.FilePath);
            }
        }
        catch (Exception ex)
        {
            Logger.Warning(ex, "中止传输时删除半成品文件失败：{FilePath}", ctx.FilePath);
        }
    }
}
