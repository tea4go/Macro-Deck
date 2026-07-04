using SuchByte.MacroDeck.GUI.Dialogs;
using SuchByte.MacroDeck.Language;
using SuchByte.MacroDeck.Utils;
using SuchByte.MacroDeck.Variables;
using MessageBox = SuchByte.MacroDeck.GUI.CustomControls.MessageBox;

namespace SuchByte.MacroDeck.GUI.CustomControls.Variables;

public partial class VariableItem : RoundedUserControl
{
    /// <summary>
    /// 设计时的原始宽度，用于布局重算的基准。
    /// </summary>
    private static readonly int DesignWidth = 900;
    /// <summary>
    /// 设计时 lblName 的原始宽度。
    /// </summary>
    private static readonly int DesignLblNameWidth = 223;

    public Variable Variable;

    /// <summary>已订阅 SizeChanged 的父容器引用；Dispose 时用于精确解绑，避免内存泄漏。</summary>
    private Control? _observedParent;

    public VariableItem(Variable variable)
    {
        Variable = variable;
        InitializeComponent();
        // 挂在 Disposed 事件上而非重写 Dispose，避免与 Designer 生成的 Dispose 方法冲突
        Disposed += VariableItem_Disposed;
    }

    public new void Update()
    {
        Invoke(() =>
        {
            lblName.Text = Variable.Name;
            lblType.Text = Variable.Type;
            lblValue.Text = Variable.Value;
            lblDescription.Text = Variable.Description ?? string.Empty;
            lblCreator.Text = Variable.Creator;

            // 说明文本可能超出列宽，用 tooltip 展示完整内容；空说明时清空 tooltip 避免残留
            tooltipDesc.SetToolTip(lblDescription, lblDescription.Text);
            tooltipDesc.SetToolTip(lblName, lblDescription.Text);
        });
    }

    /// <summary>
    /// 根据当前字体和父容器宽度自适应调整控件布局。
    /// 将自身宽度扩展到填满父容器，额外宽度归给名称列吸收；
    /// 右侧编辑/删除按钮始终锚在容器右边缘，防止被裁剪；
    /// Creator 与 Description 列宽度动态收缩，避免被右侧按钮覆盖。
    /// </summary>
    private void AdjustLayout()
    {
        // 获取父容器可用宽度
        var parentWidth = Parent?.ClientSize.Width ?? Width;
        var availableWidth = parentWidth - Margin.Horizontal;

        // 自身宽度对齐父容器（撑满，不多不少）
        if (availableWidth > 0 && Width != availableWidth)
        {
            Width = availableWidth;
        }

        // 将额外宽度分配给 lblName（名称列），右移后续控件
        var extraWidth = Width - DesignWidth;
        if (extraWidth > 0)
        {
            lblName.Width = DesignLblNameWidth + extraWidth;
            lblType.Left = 237 + extraWidth;
            lblValue.Left = 357 + extraWidth;
            lblDescription.Left = 543 + extraWidth;
            lblCreator.Left = 729 + extraWidth;
        }
        else
        {
            // 宽度不足时回到设计位置，避免累积偏移
            lblName.Width = DesignLblNameWidth;
            lblType.Left = 237;
            lblValue.Left = 357;
            lblDescription.Left = 543;
            lblCreator.Left = 729;
        }

        // 右侧按钮永远锚在容器右边缘，从右向左排列
        const int rightPad = 5;
        const int btnGap = 3;
        btnDelete.Left = Width - btnDelete.Width - rightPad;
        btnEdit.Left = btnDelete.Left - btnEdit.Width - btnGap;

        // Creator 宽度自适应，右边缘不越过 btnEdit
        var creatorMaxRight = btnEdit.Left - btnGap;
        if (lblCreator.Left < creatorMaxRight)
        {
            lblCreator.Width = Math.Max(0, creatorMaxRight - lblCreator.Left);
        }

        // Description 宽度自适应，右边缘不越过 lblCreator
        var descMaxRight = lblCreator.Left - btnGap;
        if (lblDescription.Left < descMaxRight)
        {
            lblDescription.Width = Math.Max(0, descMaxRight - lblDescription.Left);
        }

        // 按当前字体高度调整行高（文字高度 + 上下边距）
        var rowHeight = LayoutHelper.GetTextHeight(this) + 10;
        if (Height < rowHeight)
        {
            Height = rowHeight;
        }

        // 垂直居中各子控件
        var centerY = (Height - lblName.Height) / 2;
        lblName.Top = centerY;
        lblType.Top = (Height - lblType.Height) / 2;
        lblValue.Top = (Height - lblValue.Height) / 2;
        lblDescription.Top = (Height - lblDescription.Height) / 2;
        lblCreator.Top = (Height - lblCreator.Height) / 2;
        btnEdit.Top = (Height - btnEdit.Height) / 2;
        btnDelete.Top = (Height - btnDelete.Height) / 2;
    }

    private void BtnEdit_Click(object sender, EventArgs e)
    {
        using var variableDialog = new VariableDialog(Variable);
        variableDialog.ShowDialog();
    }

    private void BtnDelete_Click(object sender, EventArgs e)
    {
        // 非用户创建的变量（如插件生成）不允许直接删除，避免破坏插件数据
        if (Variable.Creator != "User")
        {
            return;
        }

        using var msgBox = new MessageBox();
        if (msgBox.ShowDialog(LanguageManager.Strings.AreYouSure,
                string.Format(LanguageManager.Strings.VariableXGetsDeleted, Variable.Name),
                MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            VariableManager.DeleteVariable(Variable.Name);
        }
    }

    private void VariableItem_Load(object sender, EventArgs e)
    {
        FontManager.Apply(this);
        AdjustLayout();
        Update();

        // 插件生成的变量不允许直接删除，隐藏删除按钮避免误操作
        btnDelete.Visible = Variable.Creator == "User";

        // 订阅父容器尺寸变化，动态跟随 variablesPanel 宽度撑满，避免右侧留白或被裁剪
        _observedParent = Parent;
        if (_observedParent != null)
        {
            _observedParent.SizeChanged += Parent_SizeChanged;
        }
    }

    private void Parent_SizeChanged(object sender, EventArgs e)
    {
        if (!IsDisposed && !Disposing)
        {
            AdjustLayout();
        }
    }

    private void VariableItem_Disposed(object sender, EventArgs e)
    {
        if (_observedParent != null)
        {
            _observedParent.SizeChanged -= Parent_SizeChanged;
            _observedParent = null;
        }
    }
}
