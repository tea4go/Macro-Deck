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
    /// 响应式两行布局：
    ///   [ lblPlugin        ]  [ lblConfigurationSummary ]  [ panelEdit ]
    ///   [ lblAction        ]
    /// - panelEdit 靠右
    /// - flowLayoutPanel1 填满 panelEdit 左侧，内部 panel1（左列两行标签）与
    ///   lblConfigurationSummary（中列）横向不换行
    /// </summary>
    private void AdjustLayout()
    {
        const int gap = 4;

        SuspendLayout();

        // 左列两行：lblPlugin 顶部，lblAction 紧跟其下方
        lblPlugin.Top = 8;
        lblAction.Top = lblPlugin.Bottom + 2;

         // panelEdit 靠右边缘
        panelEdit.Left = ClientSize.Width - Padding.Right - panelEdit.Width;

        // flowLayoutPanel1 占满 panelEdit 左侧所有空间
        var newFlowWidth = panelEdit.Left - flowLayoutPanel1.Left - gap;
        if (newFlowWidth > 0 && flowLayoutPanel1.Width != newFlowWidth)
        {
            flowLayoutPanel1.Width = newFlowWidth;
        }

        // 关键：让 panel1 与 lblConfigurationSummary 横向排列，不换行
        flowLayoutPanel1.WrapContents = false;

        // lblConfigurationSummary 吃掉 panel1 右侧的剩余空间，高度与 panel1 一致
        var summaryWidth = flowLayoutPanel1.ClientSize.Width
                           - panel1.Width - panel1.Margin.Horizontal
                           - lblConfigurationSummary.Margin.Horizontal;
        if (summaryWidth > 0 && lblConfigurationSummary.Width != summaryWidth)
        {
            lblConfigurationSummary.Width = summaryWidth;
        }
        if (lblConfigurationSummary.Height != panel1.Height)
        {
            lblConfigurationSummary.Height = panel1.Height;
        }

        // ActionItem 高度容纳 panel1 与 panelEdit 中的较高者
        var contentHeight = Math.Max(panel1.Height, panelEdit.Height);
        var minHeight = Padding.Vertical + contentHeight + gap;
        if (Height < minHeight)
        {
            Height = minHeight;
        }

        // panelEdit 相对 ActionItem 可用高度垂直居中
        panelEdit.Top = Padding.Top + (Height - Padding.Vertical - panelEdit.Height) / 2;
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
