using SuchByte.MacroDeck.Language;
using SuchByte.MacroDeck.Utils;

namespace SuchByte.MacroDeck.GUI.CustomControls.ButtonEditor;


public partial class EventSelector : RoundedUserControl
{
    private ActionButton.ActionButton actionButton;

    public EventSelector(ActionButton.ActionButton actionButton)
    {
        this.actionButton = actionButton;
        InitializeComponent();
        btnAddEvent.Text = "+ " + LanguageManager.Strings.Event;
    }

    /// <summary>
    /// EventSelector 是在 ButtonEditor_Shown 里动态实例化的，晚于 DialogForm.OnLoad 递归
    /// 应用字体的时机，所以此处必须自行调 FontManager.Apply 把配置字体递归应用到 btnAddEvent
    /// 等静态子控件以及后续加入的 EventItem。
    /// </summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        FontManager.Apply(this);
    }

    public List<EventItem> EventItems()
    {
        var eventItems = new List<EventItem>();
        foreach (EventItem eventItem in eventsList.Controls)
        {
            eventItems.Add(eventItem);
        }

        return eventItems;
    }

    private void BtnAddEvent_Click(object sender, EventArgs e)
    {
        var eventItem = new EventItem(actionButton);
        AddEventItem(eventItem);
    }

    private void AddEventItem(EventItem eventItem)
    {
        eventsList.Controls.Add(eventItem);
        eventItem.OnRemoveClick += RemoveClicked;
    }


    private void RemoveClicked(object sender, EventArgs e)
    {
        var eventItem = sender as EventItem;
        actionButton.EventListeners?.Remove(eventItem.EventListener);
        eventItem.OnRemoveClick -= RemoveClicked;
        eventsList.Controls.Remove(eventItem);
    }

    public void RefreshEventsList()
    {
        foreach (Control control in eventsList.Controls)
        {
            ((EventItem)control).OnRemoveClick -= RemoveClicked;
        }

        eventsList.Controls.Clear();
        if (actionButton.EventListeners == null)
        {
            return;
        }

        foreach (var eventListener in actionButton.EventListeners)
        {
            var eventItem = new EventItem(actionButton, eventListener);
            AddEventItem(eventItem);
        }
    }
}
