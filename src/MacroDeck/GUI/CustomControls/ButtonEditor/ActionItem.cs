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
    /// 响应式布局：panelEdit 靠右对齐，flowLayoutPanel1 填满其左侧；
    /// 同时确保高度能容纳两行标签（插件名 + 动作名）。
    /// </summary>
    private void AdjustLayout()
    {
        const int gap = 4;

        SuspendLayout();

        // panelEdit 靠右边缘
        panelEdit.Left = ClientSize.Width - Padding.Right - panelEdit.Width;

        // flowLayoutPanel1 占满 panelEdit 左侧的所有可用空间
        var leftEdge = flowLayoutPanel1.Left;
        var newFlowWidth = panelEdit.Left - leftEdge - gap;
        if (newFlowWidth > 0 && flowLayoutPanel1.Width != newFlowWidth)
        {
            flowLayoutPanel1.Width = newFlowWidth;
        }

        // lblConfigurationSummary 跟随 flowLayoutPanel1 内部宽度
        var summaryWidth = flowLayoutPanel1.ClientSize.Width - gap;
        if (summaryWidth > 0 && lblConfigurationSummary.Width != summaryWidth)
        {
            lblConfigurationSummary.Width = summaryWidth;
        }

        // 确保高度足够容纳 panel1（两行标签）+ Padding
        var minHeight = Padding.Vertical + Math.Max(panel1.Height + lblConfigurationSummary.Height, panelEdit.Height) + gap;
        if (Height < minHeight)
        {
            Height = minHeight;
        }

        lblPlugin.Top = 10;
        lblAction.Top = minHeight / 2;

        // panelEdit 在自身行内垂直居中
        panelEdit.Top = Padding.Top + (panel1.Height - panelEdit.Height) / 2;
        if (panelEdit.Top < Padding.Top)
        {
            panelEdit.Top = Padding.Top;
        }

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
