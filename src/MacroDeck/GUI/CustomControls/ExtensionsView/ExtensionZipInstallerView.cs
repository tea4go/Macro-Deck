using System.ComponentModel;
using Serilog;
using SuchByte.MacroDeck.ExtensionStore;
using SuchByte.MacroDeck.Icons;
using SuchByte.MacroDeck.Language;
using SuchByte.MacroDeck.Models;
using SuchByte.MacroDeck.Plugins;
using SuchByte.MacroDeck.Utils;

namespace SuchByte.MacroDeck.GUI.CustomControls.ExtensionsView;

public partial class ExtensionZipInstallerView : UserControl
{
    private static readonly ILogger Logger = Log.ForContext(typeof(ExtensionZipInstallerView));

    public event EventHandler RequestClose;

    public ExtensionManifestModel ExtensionManifestModel;


    public ExtensionZipInstallerView()
    {
        InitializeComponent();
        Dock = DockStyle.Fill;
        label1.Text = LanguageManager.Strings.Author;
        lblPackageId.Text = LanguageManager.Strings.PackageId;
        lblZipPath.Text = LanguageManager.Strings.Path;
        btnInstall.Text = LanguageManager.Strings.Install;
        // 覆盖 designer 里写死的英文警告文本，改用本地化字符串
        roundedTextBox1.PlaceHolderText = LanguageManager.Strings.InstallFromZipWarning;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // 与 ExtensionStoreView / InstalledExtensionsView 保持一致：加载时把整棵控件树的字体
        // 替换成用户在设置里配置的字体族与字号
        FontManager.Apply(this);
    }

    private void BtnSelectFile_Click(object sender, EventArgs e)
    {
        dlgSelectPluginFile.FileOk += DlgSelectPluginFile_FileOk;
        dlgSelectPluginFile.ShowDialog();
    }

    private void DlgSelectPluginFile_FileOk(object sender, CancelEventArgs e)
    {
        var dialog = sender as OpenFileDialog;
        try
        {
            ExtensionManifestModel = ExtensionManifestModel.FromZipFilePath(dialog.FileName);
            txtZipPath.Text = dialog.FileName;
            txtPackageId.Text = ExtensionManifestModel.PackageId;
            txtAuthor.Text = ExtensionManifestModel.Author;

            btnInstall.Enabled = true;
        }
        catch (Exception)
        {
            btnInstall.Enabled = false;
            Logger.Error("提供的 ZIP 安装包无效或已损坏");
        }
    }

    private void BtnInstall_Click(object sender, EventArgs e)
    {
        try
        {
            if (ExtensionManifestModel != null)
            {
                switch (ExtensionManifestModel.Type)
                {
                    case ExtensionType.Plugin:
                        PluginManager.InstallPluginFromZip(txtZipPath.Text);
                        break;
                    case ExtensionType.IconPack:
                        IconManager.InstallIconPackZip(txtZipPath.Text);
                        break;
                }
            }

            RequestClose(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "安装插件压缩包失败：{ZipPath}", txtZipPath.Text);
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        RequestClose(this, EventArgs.Empty);
    }
}
