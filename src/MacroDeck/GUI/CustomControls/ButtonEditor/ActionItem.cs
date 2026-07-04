using Serilog;
using SuchByte.MacroDeck.Interfaces;
using SuchByte.MacroDeck.Plugins;

namespace SuchByte.MacroDeck.GUI.CustomControls.ButtonEditor;


public partial class ActionItem : UserControl, IActionConditionItem
{
    private static readonly ILogger Logger = Log.ForContext(typeof(ActionItem));

    public PluginAction? Action { get; set; }

    public event EventHandler OnRemoveClick;
    public event EventHandler OnEditClick;
    public event EventHandler OnMoveUpClick;
    public event EventHandler OnMoveDownClick;


    public ActionItem(PluginAction? macroDeckAction)
    {
        Action = macroDeckAction;
        InitializeComponent();
        lblPlugin.Text = PluginManager.GetPluginByAction(Action).Name;
        lblAction.Text = Action.Name;
        lblConfigurationSummary.Text = Action.ConfigurationSummary;
        SizeChanged += (_, _) => AdjustLayout();
    }

    private void ActionItem_Load(object sender, EventArgs e)
    {
        Logger.Information("ActionItem_Load 触发，准备应用配置字体。Family={Family}, Size={Size}, Bold={Bold}",
            Utils.FontManager.FontFamily, Utils.FontManager.FontSize, Utils.FontManager.FontBold);
        Utils.FontManager.Apply(this);
        Logger.Information("ActionItem 字体应用完成。lblPlugin=[{LblPlugin}], lblAction=[{LblAction}]",
            lblPlugin.Font, lblAction.Font);
        AdjustLayout();
    }

    /// <summary>
    /// 响应式两行三列布局：
    ///   ┌ panel1 ────────────┐┌ lblConfigurationSummary ─────┐┌ panelEdit ┐
    ///   │ lblPlugin             ││                                ││           │
    ///   │ lblAction             ││                                ││           │
    ///   └──────────────────┘└─────────────────────────┘└────────┘
    /// Designer 原本走 flowLayoutPanel1.Dock=Left + WrapContents=true 的 3 行流式布局，
    /// 字体变大后 panel1.Height 会超出 flowLayoutPanel1 可视高度导致 lblAction 被裁；
    /// 这里把 flowLayoutPanel1 改成完全手动定位（Dock=None），一次性算好所有子控件位置。
    /// </summary>
    private void AdjustLayout()
    {
        const int gap = 4;

        SuspendLayout();

        // 1) 左列两行：lblPlugin 顶部，lblAction 紧跟其下方（panel1 AutoSize 会自动收敛）
        lblPlugin.Top = 5;
        lblAction.Top = lblPlugin.Bottom + 2;

        // 2) panelEdit 靠右
        panelEdit.Left = ClientSize.Width - Padding.Right - panelEdit.Width;

        // 3) 让 FlowLayoutPanel 走"横向不换行"模式，改 Dock=None 后手动定位/尺寸
        flowLayoutPanel1.Dock = DockStyle.None;
        flowLayoutPanel1.WrapContents = false;
        flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
        flowLayoutPanel1.Left = Padding.Left;
        // 宽度 = ActionItem 宽度 - panelEdit 宽度 - 5（用户约定：panelEdit 前留 5px 间距）
        flowLayoutPanel1.Width = Width - panelEdit.Width - 5;

        // 4) lblConfigurationSummary 吃掉 panel1 右侧剩余空间（FlowLayoutPanel 会自动放到 panel1 右侧）
        var summaryWidth = flowLayoutPanel1.ClientSize.Width
                           - panel1.Width - panel1.Margin.Horizontal
                           - lblConfigurationSummary.Margin.Horizontal;
        if (summaryWidth < 0)
        {
            summaryWidth = 0;
        }
        lblConfigurationSummary.Width = summaryWidth;
        lblConfigurationSummary.Height = panel1.Height;

        // 5) flowLayoutPanel1 高度 = panel1 高度 + Padding，确保两行标签完整可见
        flowLayoutPanel1.Height = panel1.Height + flowLayoutPanel1.Padding.Vertical;

        // 6) ActionItem 高度 = max(flowLayoutPanel1, panelEdit) + Padding
        var contentHeight = Math.Max(flowLayoutPanel1.Height, panelEdit.Height);
        var minHeight = Padding.Vertical + contentHeight + gap;
        if (Height < minHeight)
        {
            Height = minHeight;
        }

        // 7) flowLayoutPanel1 与 panelEdit 相对 ActionItem 可用高度垂直居中
        var innerHeight = Height - Padding.Vertical;
        flowLayoutPanel1.Top = Padding.Top + (innerHeight - flowLayoutPanel1.Height) / 2;
        panelEdit.Top = Padding.Top + (innerHeight - panelEdit.Height) / 2;
        if (flowLayoutPanel1.Top < Padding.Top) flowLayoutPanel1.Top = Padding.Top;
        if (panelEdit.Top < Padding.Top) panelEdit.Top = Padding.Top;

        ResumeLayout(true);
    }


    private void BtnRemove_Click(object sender, EventArgs e)
    {
        OnRemoveClick?.Invoke(this, EventArgs.Empty);
    }

    private void BtnEdit_Click(object sender, EventArgs e)
    {
        OnEditClick?.Invoke(this, EventArgs.Empty);
    }

    private void btnUp_Click(object sender, EventArgs e)
    {
        OnMoveUpClick?.Invoke(this, EventArgs.Empty);
    }

    private void btnDown_Click(object sender, EventArgs e)
    {
        OnMoveDownClick?.Invoke(this, EventArgs.Empty);
    }
}
