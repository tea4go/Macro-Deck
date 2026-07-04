using System.Text.RegularExpressions;
using Serilog;
using SQLite;
using SuchByte.MacroDeck.CottleIntegration;
using SuchByte.MacroDeck.Plugins;
using SuchByte.MacroDeck.StartupConfig;

namespace SuchByte.MacroDeck.Variables;

public static class VariableManager
{
    private static readonly ILogger Logger = Log.ForContext(typeof(VariableManager));

    private static SQLiteConnection _database;

    internal static event EventHandler OnVariableChanged;
    internal static event EventHandler OnVariableRemoved;


    /// <summary>
    /// Use GetVariables(MacroDeckPlugin macroDeckPlugin)
    /// </summary>
    internal static TableQuery<Variable> ListVariables =>
        _database.Table<Variable>().OrderBy(v => v.Name);

    public static Variable[] Variables =>
        ListVariables.ToArray();

    public static List<Variable> GetVariables(MacroDeckPlugin macroDeckPlugin)
    {
        return _database.Table<Variable>()
            .Where(x => x.Creator.ToLower() == macroDeckPlugin.Name.ToLower())
            .OrderBy(x => x.Name)
            .ToList();
    }

    public static Variable GetVariable(MacroDeckPlugin macroDeckPlugin, string variableName)
    {
        return ListVariables.FirstOrDefault(x =>
            x.Creator == macroDeckPlugin.Name &&
            x.Name.ToLower() == variableName.ToLower());
    }

    internal static void InsertVariable(Variable variable)
    {
        if (ListVariables.Any(x => x.Name.ToLower() == variable.Name.ToLower()))
        {
            return;
        }

        _database.Insert(variable);
    }

    internal static Variable? SetValue(string name, object value, VariableType type, string creator = "User", string? description = null)
    {
        name = ConvertNameString(name);
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var variable = _database.Table<Variable>().FirstOrDefault(v => v.Name == name);
        var isNewVariable = variable == null;
        if (isNewVariable)
        {
            variable = new Variable
            {
                Name = name,
                // 新变量创建时若指定了描述，直接随 Insert 一次写入，避免额外 UPDATE
                Description = description ?? string.Empty
            };
            _database.Insert(variable);
        }

        variable.Type = type.ToString();
        variable.Creator = creator;

        // 已有变量场景下：description 传入且与当前值不同，则本次一并更新（合并到下方的 Update 里）
        var descriptionChanged = !isNewVariable
            && description != null
            && variable.Description != description;
        if (descriptionChanged)
        {
            variable.Description = description!;
        }

        if (variable.Value.Equals(value) && !descriptionChanged)
        {
            return variable;
        }

        switch (type)
        {
            case VariableType.Bool:
                if (bool.TryParse(value.ToString(), out var boolResult))
                {
                    value = boolResult;
                }
                else
                {
                    value = false;
                }

                variable.Value = value.ToString();
                break;
            case VariableType.Float:
                if (float.TryParse(value.ToString().Replace(".",
                        Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator),
                    out var floatResult))
                {
                    value = floatResult;
                }
                else
                {
                    value = 0.0f;
                }

                variable.Value = ((float)value).ToString();
                break;
            case VariableType.Integer:
                if (int.TryParse(value.ToString(), out var intResult))
                {
                    value = intResult;
                }
                else
                {
                    value = 0;
                }

                variable.Value = value.ToString();
                break;
            case VariableType.String:
            default:
                variable.Value = value.ToString();
                break;
        }

        try
        {
            _database.Update(variable);
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "更新变量 {VariableName} 时发生错误", variable.Name);
        }

        OnVariableChanged?.Invoke(variable, EventArgs.Empty);

        return variable;
    }

    internal static Variable SetValue(string name,
        object value,
        VariableType type,
        string[] suggestions,
        string creator = "User")
    {
        var variable = SetValue(name, value, type, creator);
        variable.Suggestions = suggestions;

        return variable;
    }

    /// <summary>
    /// Set the value of an variable. If the variable does not exists, Macro Deck automatically creates it.
    /// </summary>
    /// <param name="name">Name of the variable</param>
    /// <param name="value">Value of the variable</param>
    /// <param name="type">Type of the variable</param>
    /// <param name="plugin">The instance of your plugin</param>
    /// <param name="suggestions">Suggestions for the value.</param>
    public static void SetValue(string name,
        object value,
        VariableType type,
        MacroDeckPlugin plugin,
        string[] suggestions = null)
    {
        SetValue(name, value, type, suggestions, plugin.Name);
    }

    [Obsolete("Remove save parameter")]
    public static void SetValue(string name, object value, VariableType type, MacroDeckPlugin plugin, bool save = true)
    {
        SetValue(name, value, type, plugin.Name);
    }


    [Obsolete("Remove save parameter")]
    public static void SetValue(string name,
        object value,
        VariableType type,
        MacroDeckPlugin plugin,
        string[] suggestions,
        bool save = true)
    {
        SetValue(name, value, type, suggestions, plugin.Name);
    }

    /// <summary>
    /// Deletes a variable
    /// </summary>
    /// <param name="name">Name of the variable</param>
    public static void DeleteVariable(string name)
    {
        _database.Delete(new Variable { Name = name });
        OnVariableRemoved?.Invoke(name, EventArgs.Empty);
        Logger.Debug("已删除变量 {VariableName}", name);
    }

    /// <summary>
    /// 仅更新变量的说明字段。SetValue 不涉及 Description，独立方法保持 API 干净。
    /// </summary>
    internal static void UpdateDescription(string name, string description)
    {
        var variable = _database.Table<Variable>().FirstOrDefault(v => v.Name == name);
        if (variable == null)
        {
            return;
        }

        description ??= string.Empty;
        if (variable.Description == description)
        {
            return;
        }

        variable.Description = description;
        try
        {
            _database.Update(variable);
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "更新变量 {VariableName} 说明时发生错误", name);
            return;
        }

        OnVariableChanged?.Invoke(variable, EventArgs.Empty);
    }

    /// <summary>
    /// 供插件调用：更新变量说明字段（会自动应用变量名规范化）。
    /// 若变量不存在则忽略——先调用 SetValue 建立变量，再调用本方法设置说明。
    /// </summary>
    /// <param name="plugin">插件实例</param>
    /// <param name="name">变量名（未规范化时也可传入，会自动做 ConvertNameString）</param>
    /// <param name="description">说明文本；传 null 视作空字符串</param>
    public static void SetDescription(MacroDeckPlugin plugin, string name, string description)
    {
        UpdateDescription(ConvertNameString(name), description);
    }

    [Obsolete("Use TemplateManager.RenderTemplate")]
    public static string RenderTemplate(string template)
    {
        return TemplateManager.RenderTemplate(template);
    }

    internal static void Initialize()
    {
        Logger.Information("正在初始化变量数据库…");
        _database = new SQLiteConnection(ApplicationPaths.VariablesFilePath);

        _database.CreateTable<Variable>();
        _database.Table<Variable>().Where(x => x.Name == "").Delete();
        Logger.Information("发现 {VariableCount} 个变量", ListVariables.Count());
    }

    internal static void Close()
    {
        try
        {
            _database.Close();
        }
        catch (Exception ex)
        {
            Logger.Warning(ex, "关闭变量数据库时发生异常");
        }
    }

    public static string ConvertNameString(string str)
    {
        str = str.ToLower();

        var regexSpecialChars = new Regex("[ |\\.\\-/]");
        str = regexSpecialChars.Replace(str, "_");

        var regexUmlauts = new Regex("[äöüß]");
        var evaluator = new MatchEvaluator(UmlautsReplacer);
        return regexUmlauts.Replace(str, evaluator);
    }

    private static string UmlautsReplacer(Match m)
    {
        return m.Value switch
        {
            "ä" => "ae",
            "ö" => "oe",
            "ü" => "ue",
            "ß" => "ss",
            _ => m.Value
        };
    }
}
