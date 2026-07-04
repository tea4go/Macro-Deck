using System.Diagnostics;
using System.Text.RegularExpressions;
using FastColoredTextBoxNS;
using FastColoredTextBoxNS.Types;
using SuchByte.MacroDeck.CottleIntegration;
using SuchByte.MacroDeck.GUI.CustomControls;
using SuchByte.MacroDeck.Language;
using SuchByte.MacroDeck.Utils;
using SuchByte.MacroDeck.Variables;

namespace SuchByte.MacroDeck.GUI.Dialogs;

public partial class TemplateEditor : DialogForm
{
    private const string TrimBlankNewLine = TemplateManager.TemplateTrimBlank + "\r\n";

    private readonly TextStyle functionStyle = new(Brushes.DarkKhaki, null, FontStyle.Regular);
    private readonly TextStyle commentStyle = new(Brushes.Green, null, FontStyle.Regular);
    private readonly TextStyle operatorStyle = new(Brushes.SteelBlue, null, FontStyle.Regular);
    private readonly TextStyle commandStyle = new(Brushes.Plum, null, FontStyle.Regular);
    private readonly TextStyle variableStyle = new(Brushes.IndianRed, null, FontStyle.Regular);
    private readonly TextStyle specialStyle = new(Brushes.Lime, null, FontStyle.Regular);

    private readonly Regex commentRegex = new(@"{\s*_\}", RegexOptions.Multiline | RegexOptions.Compiled);

    private readonly Regex operatorRegex = new(@$"\b(?x: {string.Join(" | ", TemplateManager.Operators)})\b",
        RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly Regex functionRegex = new(@$"\b(?x: {string.Join(" | ", TemplateManager.Functions)})\b",
        RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly Regex commandRegex = new(@$"\b(?x: {string.Join(" | ", TemplateManager.Commands)})\b",
        RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly Regex specialRegex = new(@$"\b(?x: {string.Join(" | ", TemplateManager.Special)})\b",
        RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly Regex variableRegex;
    private bool HasTrimBlank => TemplateManager.HasTrimBlank(Template);

    public string Template
    {
        get => template.Text;
        set => template.Text = value;
    }

    private List<Variable> Variables { get; }

    private Size _originalClientSize;

    public TemplateEditor(string template = "")
    {
        InitializeComponent();
        var autocompleteMenu = new AutocompleteMenu(this.template);
        lblTemplateEngineInfo.Text = LanguageManager.Strings.MacroDeckUsesCottleTemplateEngine;
        lblResultLabel.Text = LanguageManager.Strings.Result;
        btnVariables.Text = LanguageManager.Strings.Variable;
        checkTrimBlankLines.Text = LanguageManager.Strings.TrimBlankLines;
        btnOk.Text = LanguageManager.Strings.Ok;
        btnIf.Text = LanguageManager.Strings.If;
        btnAnd.Text = LanguageManager.Strings.And;
        btnOr.Text = LanguageManager.Strings.Or;
        btnNot.Text = LanguageManager.Strings.Not;

        // ContextMenuStrip 不在窗体控件树中，FontManager.Apply 无法触及，需手动套用配置字体
        variablesContextMenu.Font = Utils.FontManager.Resolve(variablesContextMenu.Font);

        Variables = VariableManager.ListVariables.ToList();
        var variablesList = VariableManager.ListVariables.Select(v => v.Name).ToArray();

        variableRegex = new Regex(@$"\b(?x: {string.Join(" | ", variablesList)})\b",
            RegexOptions.Singleline | RegexOptions.Compiled);

        autocompleteMenu.Items.SetAutocompleteItems(TemplateManager.AllKeywords.Concat(variablesList).ToArray());

        this.template.TextChanged += Template_TextChanged;
        Template = template;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_originalClientSize.IsEmpty) _originalClientSize = ClientSize;
        LayoutHelper.AdjustAllLabelHeights(this);
        LayoutHelper.AdjustFormToFitControls(this, _originalClientSize);
    }

    private void Template_TextChanged(object? sender, TextChangedEventArgs e)
    {
        lblResult.Text = TemplateManager.RenderTemplate(Template);

        checkTrimBlankLines.Checked = HasTrimBlank;

        var range = (sender as FastColoredTextBox)!.Range;

        //clear style of changed range
        range.ClearStyle(functionStyle);
        range.ClearStyle(commentStyle);
        range.ClearStyle(operatorStyle);
        range.ClearStyle(commandStyle);
        range.ClearStyle(variableStyle);
        range.ClearStyle(specialStyle);

        range.SetStyle(commentStyle, commentRegex);
        range.SetStyle(operatorStyle, operatorRegex);
        range.SetStyle(functionStyle, functionRegex);
        range.SetStyle(commandStyle, commandRegex);
        range.SetStyle(variableStyle, variableRegex);
        range.SetStyle(specialStyle, specialRegex);
    }

    private void Insert(string str)
    {
        var selectionIndex = template.SelectionStart;
        Template = Template.Insert(selectionIndex, str);
        template.SelectionStart = selectionIndex;
        template.SelectionLength = str.Length;
    }

    private void BtnIf_Click(object sender, EventArgs e)
    {
        Insert(string.Format("{{if VARIABLE: {0}true{0} |else: {0}false{0}}}", Environment.NewLine));
    }

    private void BtnAnd_Click(object sender, EventArgs e)
    {
        Insert("{and(2 < 3, 5 > 1)}");
    }

    private void BtnOr_Click(object sender, EventArgs e)
    {
        Insert("{or(2 = 3, 5 > 1)}");
    }

    private void BtnNot_Click(object sender, EventArgs e)
    {
        Insert("{not(1 = 2)}");
    }

    private void BtnVariables_Click(object sender, EventArgs e)
    {
        variablesContextMenu.Items.Clear();
        foreach (var variable in Variables)
        {
            var hasDesc = !string.IsNullOrWhiteSpace(variable.Description);
            var item = new ToolStripMenuItem
            {
                ForeColor = Color.White,
                // 展示 "变量名 (描述)"；无描述时仅显示变量名。变量原始名保存在 Tag，供 Click 使用
                Text = hasDesc ? $"{variable.Name} - ({variable.Description})" : variable.Name,
                Tag = variable.Name
            };
            item.Click += Item_Click;
            variablesContextMenu.Items.Add(item);
        }

        variablesContextMenu.Show(PointToScreen(new Point(((ButtonPrimary)sender).Bounds.Left,
            ((ButtonPrimary)sender).Bounds.Bottom)));
    }

    private void Item_Click(object? sender, EventArgs e)
    {
        var item = (ToolStripMenuItem)sender!;
        var variableName = item.Tag as string ?? item.Text;
        Insert($"{{{variableName}}}");
    }

    private void LblTemplateEngineInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://cottle.readthedocs.io/en/stable/page/03-builtin.html",
            UseShellExecute = true
        });
    }

    private void BtnOk_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void CheckTrimBlankLines_CheckedChanged(object sender, EventArgs e)
    {
        var hasTrimBlank = HasTrimBlank; //evaluate once
        if (checkTrimBlankLines.Checked && !hasTrimBlank)
        {
            Template = Template.Insert(0, TrimBlankNewLine);
        }
        else if (!checkTrimBlankLines.Checked && hasTrimBlank)
        {
            Template = Template.Replace(TrimBlankNewLine, string.Empty)
                .Replace(TemplateManager.TemplateTrimBlank, string.Empty);
        }
    }
}
