using Serilog;
using SuchByte.MacroDeck.ActionButton;
using SuchByte.MacroDeck.ActionButton.Plugin;
using SuchByte.MacroDeck.Events;
using SuchByte.MacroDeck.Interfaces;
using SuchByte.MacroDeck.Language;
using SuchByte.MacroDeck.Plugins;

namespace SuchByte.MacroDeck.GUI.CustomControls.ButtonEditor;

public partial class EventItem : UserControl
{
    private static readonly ILogger Logger = Log.ForContext(typeof(EventItem));

    public event EventHandler EventChanged;
    public event EventHandler OnRemoveClick;

    //public IMacroDeckEvent MacroDeckEvent { get { return _macroDeckEvent; } }
    //public List<PluginAction> Actions { get { return _macroDeckActions; } }

    public EventListener EventListener;

    private ActionButton.ActionButton _actionButton;

    /// <summary>已订阅 SizeChanged 的父容器引用，Dispose 时用于精确解绑，避免内存泄漏。</summary>
    private Control? _observedParent;
    //private IMacroDeckEvent _macroDeckEvent;
    //private List<PluginAction> _macroDeckActions = new List<PluginAction>();

    public EventItem(ActionButton.ActionButton actionButton, EventListener eventListener = null)
    {
        _actionButton = actionButton;
        EventListener = eventListener;
        if (EventListener == null)
        {
            EventListener = new EventListener();
        }

        InitializeComponent();
        menuItemAction.Text = LanguageManager.Strings.Action;
        menuItemCondition.Text = LanguageManager.Strings.Condition;
        menuItemDelay.Text = LanguageManager.Strings.Delay;
        lblTrigger.Text = LanguageManager.Strings.Trigger;

        // ContextMenuStrip 不在窗体控件树中，FontManager.Apply 无法触及，需手动套用配置字体
        addItemContextMenu.Font = Utils.FontManager.Resolve(addItemContextMenu.Font);

        // 挂 Disposed 事件解绑父 SizeChanged 订阅，避免内存泄漏
        Disposed += EventItem_Disposed;
    }

    private void EventItem_Load(object sender, EventArgs e)
    {
        Logger.Information("EventItem_Load 触发，准备应用配置字体。Family={Family}, Size={Size}, Bold={Bold}",
            Utils.FontManager.FontFamily, Utils.FontManager.FontSize, Utils.FontManager.FontBold);
        Utils.FontManager.Apply(this);
        Logger.Information("EventItem 字体应用完成。lblTrigger=[{LblTrigger}], eventBox=[{EventBox}]",
            lblTrigger.Font, eventBox.Font);
        AdjustHeaderLayout();
        LoadEvents();
        RefreshActions();

        // 订阅父容器 SizeChanged，实现响应式撑满父面板
        _observedParent = Parent;
        if (_observedParent != null)
        {
            _observedParent.SizeChanged += Parent_SizeChanged;
        }

        // 新增子动作项时也同步宽度（模仿 ConditionItem.SyncInnerWidths 的模式）
        actionsList.ControlAdded += (_, _) => SyncChildWidths();
    }

    private void Parent_SizeChanged(object sender, EventArgs e)
    {
        if (!IsDisposed && !Disposing)
        {
            AdjustHeaderLayout();
        }
    }

    private void EventItem_Disposed(object sender, EventArgs e)
    {
        if (_observedParent != null)
        {
            _observedParent.SizeChanged -= Parent_SizeChanged;
            _observedParent = null;
        }
    }

    /// <summary>
    /// 精确排列首行控件："触发"标签 → 事件下拉框 → 参数下拉框 → 删除按钮，
    /// 同时同步 MinimumSize/MaximumSize 和内部 actionsList 宽度，让 EventItem 撑满父容器。
    /// </summary>
    private void AdjustHeaderLayout()
    {
        const int leftPad = 9;
        const int rightPad = 5;
        const int gap = 8;

        // 父容器可用宽度（去掉 EventItem 自身外 Margin）
        var parentWidth = Parent?.ClientSize.Width ?? Width;
        var availableWidth = parentWidth - Margin.Horizontal;
        if (availableWidth <= 0)
        {
            return;
        }

        SuspendLayout();

        // 先通过 MinimumSize/MaximumSize.Width 把 EventItem.Width 固定到 availableWidth，
        // 让 AutoSize / Anchor 在设置子控件位置之前完成扩展；否则改子控件 Left 时
        // Anchor.Right 会先记录相对旧 Width 的错误距离，后续 Width 变化后位置全乱。
        MinimumSize = new Size(availableWidth, MinimumSize.Height);
        MaximumSize = new Size(availableWidth, 0);

        // 内部动作列表跟随 EventItem 宽度（flowLayoutPanel1 是 AutoSize，会跟着 actionsList 变化）
        var innerWidth = availableWidth - flowLayoutPanel1.Left;
        if (innerWidth > 0)
        {
            actionsList.MinimumSize = new Size(innerWidth, actionsList.MinimumSize.Height);
            actionsList.MaximumSize = new Size(innerWidth, 0);
        }

        // 首行子控件按 availableWidth 精确排列
        lblTrigger.Left = leftPad;
        btnRemove.Left = availableWidth - btnRemove.Width - rightPad;

        var middleStart = lblTrigger.Right + gap;
        var middleEnd = btnRemove.Left - gap;
        var comboWidth = Math.Max(0, (middleEnd - middleStart - gap) / 2);

        eventBox.Left = middleStart;
        eventBox.Width = comboWidth;
        eventParameter.Left = eventBox.Right + gap;
        eventParameter.Width = comboWidth;

        // 两个 RoundedComboBox 各自 UpdateControlHeight 时机不同，可能因 borderlessComboBox1
        // 内部 Height 稳定值不同而落差；这里以 eventBox 为准强制同高，视觉一致
        eventParameter.Height = eventBox.Height;

        // 首行其他控件相对 eventBox 中线上下居中；否则 Designer 硬编码 Top 会与运行时
        // UpdateControlHeight 计算出的下拉框 Top/Height 错位，视觉上删除按钮/标签偏上或偏下
        var rowMidY = eventBox.Top + eventBox.Height / 2;
        lblTrigger.Top = rowMidY - lblTrigger.Height / 2;
        eventParameter.Top = eventBox.Top;
        btnRemove.Top = rowMidY - btnRemove.Height / 2;

        // 让 actionsList 内部每一项也撑满 actionsList 宽度
        SyncChildWidths();

        ResumeLayout(true);
    }

    /// <summary>
    /// 让 actionsList 内部所有 ActionItem/ConditionItem/DelayItem 的宽度都撑满 actionsList，
    /// 避免 EventItem 变宽后动作项仍保持 Designer 硬编码宽度导致右侧留白。
    ///
    /// 注意：不能用 actionsList.ClientSize.Width 作为基准——actionsList 与 flowLayoutPanel1
    /// 都是 AutoSize=GrowAndShrink，若把子项按 actionsList.ClientSize 撑开，AutoSize 会反过来
    /// 跟着子项扩宽，形成互相扩宽的循环，最终溢出 EventItem 边界（panelEdit 被父容器裁剪）。
    /// 这里改用 EventItem 自身可用宽度 - flowLayoutPanel1.Left 作为稳定基准。
    /// </summary>
    private void SyncChildWidths()
    {
        // 5 px 右侧 buffer，防止 AutoSize 累积微小差值溢出到父容器外
        var innerWidth = ClientSize.Width - flowLayoutPanel1.Left - 5;
        if (innerWidth <= 0) return;

        actionsList.SuspendLayout();
        foreach (Control child in actionsList.Controls)
        {
            ActionSelectorOnPress.ApplyFixedWidth(child, innerWidth);
        }
        actionsList.ResumeLayout();
    }


    private void LoadEvents()
    {
        eventBox.SelectedIndexChanged -= EventBox_SelectedIndexChanged;
        eventBox.Items.Clear();
        foreach (var macroDeckEvent in EventManager.RegisteredEvents)
        {
            //if (this._actionButton.EventActions.ContainsKey(macroDeckEvent.Name)) continue;
            eventBox.Items.Add(macroDeckEvent.Name);
        }

        eventBox.SelectedIndexChanged += EventBox_SelectedIndexChanged;
        eventParameter.SelectedIndexChanged += EventParameter_SelectedIndexChanged;
        if (EventListener != null && !string.IsNullOrWhiteSpace(EventListener.EventToListen))
        {
            if (!eventBox.Items.Contains(EventListener.EventToListen))
            {
                eventBox.Items.Add(EventListener.EventToListen);
            }

            eventBox.Text = EventListener.EventToListen;
            eventParameter.Text = EventListener.Parameter;
        }
    }

    private void EventParameter_SelectedIndexChanged(object sender, EventArgs e)
    {
        EventListener.Parameter = eventParameter.Text;
    }

    private void EventBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        var macroDeckEvent = EventManager.GetEventByName(eventBox.Text);
        if (macroDeckEvent == null)
        {
            return;
        }

        EventListener.EventToListen = macroDeckEvent.Name;
        eventParameter.Items.AddRange(macroDeckEvent.ParameterSuggestions.ToArray());
        EventChanged?.Invoke(EventListener.EventToListen, EventArgs.Empty);
    }

    private void AddActionItem(PluginAction? action)
    {
        if (action?.GetType() == typeof(ConditionAction))
        {
            var conditionItem = new ConditionItem(action);
            actionsList.Controls.Add(conditionItem);
            conditionItem.OnRemoveClick += RemoveClicked;
        }
        else if (action?.GetType() == typeof(DelayAction))
        {
            var delayItem = new DelayItem(action);
            actionsList.Controls.Add(delayItem);
            delayItem.OnRemoveClick += RemoveClicked;
            delayItem.OnMoveUpClick += MoveUpClicked;
            delayItem.OnMoveDownClick += MoveDownClicked;
        }
        else
        {
            var actionItem = new ActionItem(action);
            actionsList.Controls.Add(actionItem);
            actionItem.OnRemoveClick += RemoveClicked;
            actionItem.OnEditClick += EditClicked;
            actionItem.OnMoveUpClick += MoveUpClicked;
            actionItem.OnMoveDownClick += MoveDownClicked;
        }
    }


    private void RefreshActions()
    {
        SuspendLayout();
        foreach (IActionConditionItem actionItem in actionsList.Controls)
        {
            actionItem.OnRemoveClick -= RemoveClicked;
            actionItem.OnEditClick -= EditClicked;
            actionItem.OnMoveUpClick -= MoveUpClicked;
            actionItem.OnMoveDownClick -= MoveDownClicked;
        }

        actionsList.Controls.Clear();
        foreach (var action in EventListener.Actions)
        {
            AddActionItem(action);
        }

        ResumeLayout();
    }

    private void MoveUpClicked(object sender, EventArgs e)
    {
        var actionItem = sender as IActionConditionItem;
        var action = actionItem.Action;
        if (EventListener.Actions.Contains(action))
        {
            var currentIndex = EventListener.Actions.IndexOf(action);
            if (currentIndex == 0)
            {
                return;
            }

            EventListener.Actions.RemoveAt(currentIndex);
            EventListener.Actions.Insert(currentIndex - 1, action);
            actionsList.Controls.SetChildIndex((Control)actionItem, currentIndex - 1);
        }
    }

    private void MoveDownClicked(object sender, EventArgs e)
    {
        var actionItem = sender as IActionConditionItem;
        var action = ((IActionConditionItem)sender).Action;
        if (EventListener.Actions.Contains(action))
        {
            var currentIndex = EventListener.Actions.IndexOf(action);
            if (currentIndex + 1 >= EventListener.Actions.Count)
            {
                return;
            }

            EventListener.Actions.RemoveAt(currentIndex);
            EventListener.Actions.Insert(currentIndex + 1, action);
            actionsList.Controls.SetChildIndex((Control)actionItem, currentIndex + 1);
        }
    }


    private void RemoveClicked(object sender, EventArgs e)
    {
        SuspendLayout();
        var actionItem = sender as IActionConditionItem;
        if (EventListener.Actions.Contains(actionItem.Action))
        {
            EventListener.Actions.Remove(actionItem.Action);
            actionsList.Controls.Remove((Control)actionItem);
        }

        actionItem.OnRemoveClick -= RemoveClicked;
        ((Control)actionItem).Dispose();
        ResumeLayout();
    }

    private void EditClicked(object sender, EventArgs e)
    {
        var actionItem = sender as IActionConditionItem;
        using var configurator = new ActionConfigurator(actionItem.Action);
        if (configurator.ShowDialog() == DialogResult.OK)
        {
            if (configurator.Action.CanConfigure && configurator.Action.Configuration.Length == 0)
            {
                return;
            }

            if (EventListener.Actions.Contains(actionItem.Action))
            {
                var index = EventListener.Actions.IndexOf(actionItem.Action);
                EventListener.Actions.RemoveAt(index);
                EventListener.Actions.Insert(index, configurator.Action);
            }

            RefreshActions();
        }
    }


    private void BtnAdd_Click(object sender, EventArgs e)
    {
        addItemContextMenu.Show(btnAdd, new Point(0, 0 + btnAdd.Height));
    }

    private void MenuItemAction_Click(object sender, EventArgs e)
    {
        using var actionConfigurator = new ActionConfigurator();
        if (actionConfigurator.ShowDialog() == DialogResult.OK)
        {
            EventListener.Actions.Add(actionConfigurator.Action);
            AddActionItem(actionConfigurator.Action);
        }
    }

    private void MenuItemCondition_Click(object sender, EventArgs e)
    {
        var conditionItem = new ConditionItem();
        EventListener.Actions.Add(conditionItem.Action);
        AddActionItem(conditionItem.Action);
    }

    private void BtnRemove_Click(object sender, EventArgs e)
    {
        OnRemoveClick?.Invoke(this, EventArgs.Empty);
    }

    private void MenuItemDelay_Click(object sender, EventArgs e)
    {
        var delayItem = new DelayItem();
        EventListener.Actions.Add(delayItem.Action);
        AddActionItem(delayItem.Action);
    }
}
