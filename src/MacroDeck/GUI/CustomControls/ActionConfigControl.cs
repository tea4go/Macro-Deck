using SuchByte.MacroDeck.Utils;

namespace SuchByte.MacroDeck.GUI.CustomControls;

public partial class ActionConfigControl : UserControl
{
    /// <summary>
    /// Gets called when the user clicks the "Ok" button in the ActionConfigurator.
    /// Replaces the ActionSave event.
    /// </summary>
    /// <returns>return true = the user comnfigured the action; false = the user didn't configured</returns>
    public virtual bool OnActionSave()
    {
        return true;
    }

    public ActionConfigControl()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 统一给所有派生的 ActionConfig 视图应用用户配置的字体族与字号。
    /// 各视图 designer 里显式设过 Font 的控件（Label / RadioButton / RoundedComboBox 等）
    /// 若不在此处 Apply，会保留 designer 的 Tahoma，与继承父字体的其它控件视觉不一致。
    /// </summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        FontManager.Apply(this);
    }
}
