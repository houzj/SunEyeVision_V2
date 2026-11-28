using System.Xml.Linq;

namespace SunEyeVision.Plugin.Contracts.ParameterDeclarations;

/// <summary>
/// 参数页声明与公共组定义的只读解析器。
/// 规则：只读数据形状，不解释数值语义；未建模的控件保留为
/// <see cref="UnmodelledDeclarationElement"/>，不做静默丢弃（报错优先）。
/// </summary>
/// <remarks>
/// 证据状态：数据形状按原厂声明 1:1 读取，但<strong>解析规则本身（节点提取、条目身份、
/// 匿名节点命名）尚未与原厂 <c>Apps.XmlParser.ParamTab</c> 逐类对照</strong>，
/// 属待取证项，不得据此宣称"与原厂一致"。
/// </remarks>
/// <remarks>
/// 证据状态：数据形状按原厂声明 1:1 读取，但<strong>解析规则本身（节点提取、条目身份、
/// 匿名节点命名）尚未与原厂 <c>Apps.XmlParser.ParamTab</c> 逐类对照</strong>，
/// 属待取证项，不得据此宣称"与原厂一致"。
/// </remarks>
public static class ParameterDeclarationParser
{
    private static readonly HashSet<string> EnumerationKinds = new(StringComparer.Ordinal)
    {
        "Enumeration", "EnumerationG", "EnumerationObj_sub", "EnumerationBx", "EnumerationLx"
    };

    private static readonly HashSet<string> SelectorKinds = new(StringComparer.Ordinal)
    {
        "ROISelecter", "ROISelecter_Extern", "RadioSelecter", "RadioSelecter3",
        "RadioSelecterEx2", "RadioSelecterEx3", "ButtonSelecter", "ButtonSelecterAnaly"
    };

    private static readonly HashSet<string> RangeKinds = new(StringComparer.Ordinal)
    {
        "IntegerBettween", "FloatBettween"
    };

    private static readonly HashSet<string> NumericKinds = new(StringComparer.Ordinal) { "Integer", "Float" };

    private static readonly HashSet<string> CommandKinds = new(StringComparer.Ordinal)
    {
        "BottomCommand", "BottomButton", "Command", "ExecuteOnceBottomCommand",
        "ContinuousExecuteBottomCommand", "StopExecuteBottomCommand",
        "Button_ResetAlgoParams", "Button", "CommandWithTip"
    };

    /// <summary>解析一份参数页声明文件。</summary>
    public static ParameterDeclarationFile ParseFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = File.OpenRead(path);
        return Parse(stream, path);
    }

    /// <summary>解析参数页声明流（测试与打包资产共用）。</summary>
    public static ParameterDeclarationFile Parse(Stream stream, string? source = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var root = XDocument.Load(stream, LoadOptions.None).Root
            ?? throw new InvalidDataException($"参数页声明缺少根元素：{source ?? "<stream>"}。");

        var tabs = new List<ParameterDeclarationTab>();
        foreach (var tabElement in root.Element("Tabs")?.Elements("Tab") ?? Enumerable.Empty<XElement>())
        {
            var tabName = (string?)tabElement.Attribute("Name");
            if (string.IsNullOrWhiteSpace(tabName))
                throw new InvalidDataException($"参数页签缺少 Name：{source ?? "<stream>"}。");

            var categories = new List<ParameterDeclarationCategory>();
            foreach (var entry in tabElement.Element("Categorys")?.Elements() ?? Enumerable.Empty<XElement>())
            {
                if (string.Equals(entry.Name.LocalName, "GroupLinkItem", StringComparison.Ordinal))
                {
                    var link = ParseElement(entry)
                        ?? throw new InvalidDataException($"页签 {tabName} 的组引用无法解析：{source ?? "<stream>"}。");
                    // 公共组引用与普通 Category 一样显示分组标题：原厂 Blob 基本参数截图里
                    // 「图像输入」（ImageSourceGroup 引用）与「ROI区域」都带标题。
                    // 无标题分组只在原厂 CategoryNoHead 出现时成立，不能由"是不是组引用"推导。
                    categories.Add(new ParameterDeclarationCategory(
                        ((GroupReferenceElement)link).GroupName, null, CanTriggerRun: false, NoHeader: false,
                        SubscribeVisible: true, new[] { link }));
                    continue;
                }

                if (string.Equals(entry.Name.LocalName, "Category", StringComparison.Ordinal))
                {
                    categories.Add(ParseCategory(entry, source));
                    continue;
                }

                throw new InvalidDataException(
                    $"页签 {tabName} 下出现未支持的分类元素 {entry.Name.LocalName}：{source ?? "<stream>"}。");
            }

            tabs.Add(new ParameterDeclarationTab(tabName, categories.AsReadOnly()));
        }

        return new ParameterDeclarationFile(tabs.AsReadOnly(), ParseBottom(root));
    }

    /// <summary>解析公共组定义（组名 → 元素清单）。</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<ParameterDeclarationElement>> ParseGroupsFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = File.OpenRead(path);
        return ParseGroups(stream, path);
    }

    /// <summary>解析公共组定义流。</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<ParameterDeclarationElement>> ParseGroups(Stream stream, string? source = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var root = XDocument.Load(stream, LoadOptions.None).Root
            ?? throw new InvalidDataException($"公共组定义缺少根元素：{source ?? "<stream>"}。");

        var groups = new Dictionary<string, IReadOnlyList<ParameterDeclarationElement>>(StringComparer.Ordinal);
        var groupElements = root.Element("Items")?.Elements("GroupInfoItem") ?? root.Elements("GroupInfoItem");
        foreach (var groupElement in groupElements)
        {
            var name = (string?)groupElement.Attribute("Name");
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidDataException($"公共组缺少 Name：{source ?? "<stream>"}。");
            if (groups.ContainsKey(name))
                throw new InvalidDataException($"公共组名重复：{name}（{source ?? "<stream>"}）。");

            groups[name] = ParseItems(groupElement);
        }

        return groups;
    }

    /// <summary>解析算法参数默认值声明（参数名 → 默认值）。决策：名称即键，不需要槽位索引。</summary>
    public static IReadOnlyDictionary<string, string?> ParseParameterDefaultsFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = File.OpenRead(path);
        return ParseParameterDefaults(stream, path);
    }

    /// <summary>解析算法参数默认值声明流。</summary>
    public static IReadOnlyDictionary<string, string?> ParseParameterDefaults(Stream stream, string? source = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var root = XDocument.Load(stream, LoadOptions.None).Root
            ?? throw new InvalidDataException($"参数默认值声明缺少根元素：{source ?? "<stream>"}。");

        var defaults = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var item in root.Elements("ParamItem"))
        {
            var name = Text(item, "Name")
                ?? throw new InvalidDataException($"参数默认值项缺少 Name：{source ?? "<stream>"}。");
            if (!defaults.TryAdd(name, Text(item, "DefaultValue")))
                throw new InvalidDataException($"参数默认值项名称重复：{name}（{source ?? "<stream>"}）。");
        }
        return defaults;
    }

    private static ParameterDeclarationCategory ParseCategory(XElement element, string? source)    {
        var name = (string?)element.Attribute("Name");
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidDataException($"参数分类缺少 Name：{source ?? "<stream>"}。");

        return new ParameterDeclarationCategory(
            name,
            Text(element, "DisplayName"),
            CanTriggerRun: IsTrue((string?)element.Attribute("CanTriggerRun")),
            NoHeader: IsTrue((string?)element.Attribute("NoHeader")),
            SubscribeVisible: !IsFalse((string?)element.Attribute("SubscribeVisible")),
            ParseItems(element));
    }

    private static IReadOnlyList<ParameterDeclarationElement> ParseItems(XElement owner)
    {
        var items = owner.Element("Items");
        if (items is null) return Array.Empty<ParameterDeclarationElement>();

        var result = new List<ParameterDeclarationElement>();
        var index = 0;
        foreach (var child in items.Elements())
        {
            var parsed = ParseElement(child);
            if (parsed is null)
            {
                // 匿名容器（原厂折叠容器没有 Name）给确定性合成身份，避免静默丢弃。
                // 我方约定：原厂 Expand 继承 NameValueItem 并以元素名参与按名查找，
                // 同页多个折叠容器会重名，故合成唯一身份；与原厂命名不一致，待 S3 前裁定。
                // 我方约定：原厂 Expand 继承 NameValueItem 并以元素名参与按名查找，
                // 同页多个折叠容器会重名，故合成唯一身份；与原厂命名不一致，待 S3 前裁定。
                parsed = ParseElement(child, $"@{child.Name.LocalName}#{index}");
            }
            if (parsed is not null) result.Add(parsed);
            index++;
        }
        return result.AsReadOnly();
    }

    private static ParameterDeclarationElement? ParseElement(XElement element, string? fallbackName = null)
    {
        var name = (string?)element.Attribute("Name") ?? fallbackName;
        // 容器元素（Integers/Floats/EnumEntrys 等）没有 Name，由父元素读取。
        if (string.IsNullOrWhiteSpace(name)) return null;

        var common = ParseCommon(element, name);
        var kind = element.Name.LocalName;

        if (string.Equals(kind, "GroupLinkItem", StringComparison.Ordinal))
        {
            var groupName = Text(element, "LinkName")
                ?? throw new InvalidDataException($"组引用 {name} 缺少 LinkName。");
            return new GroupReferenceElement(common) { GroupName = groupName };
        }

        if (NumericKinds.Contains(kind))
        {
            return new NumberDeclarationElement(common)
            {
                NumericKind = kind,
                DefaultValue = Text(element, "DefaultValue"),
                CurValue = Text(element, "CurValue"),
                MinValue = Text(element, "MinValue"),
                MaxValue = Text(element, "MaxValue"),
                IncValue = Text(element, "IncValue"),
                Unit = Text(element, "Unit")
            };
        }

        if (string.Equals(kind, "Boolean", StringComparison.Ordinal))
        {
            return new BooleanDeclarationElement(common)
            {
                DefaultValue = Text(element, "DefaultValue"),
                CurValue = Text(element, "CurValue"),
                SelectedTips = Text(element, "SelecetedTips"),
                UnselectedTips = Text(element, "UnSelecetedTips")
            };
        }

        if (EnumerationKinds.Contains(kind))
        {
            return new EnumerationDeclarationElement(common)
            {
                EnumerationKind = kind,
                DefaultValue = Text(element, "DefaultValue"),
                CurValue = Text(element, "CurValue"),
                // 原厂 Enumeration.strChoice 缺省 "Lang_PlzChoose"：未选中时的占位文案。
                PlaceholderKey = Text(element, "StrChoice") ?? Text(element, "strChoice"),
                Entries = ParseEnumerationEntries(element)
            };
        }

        if (SelectorKinds.Contains(kind))
        {
            return new SelectorDeclarationElement(common)
            {
                SelectorKind = kind,
                DefaultValue = Text(element, "DefaultValue"),
                CurValue = Text(element, "CurValue"),
                ShapeSelection = Text(element, "ROISelection"),
                SelectType = Text(element, "SelectType"),
                FullScreenEnable = NullableBool(Text(element, "FullScreenEnable")),
                RoiMaxNum = Text(element, "RoiMaxNum"),
                ShapeModuleEnable = ParseShapeModuleEnable(element),
                IsCurRoi = NullableBool(Text(element, "IsCurROI")) ?? true,
                IsDisplaySeq = IsTrue(Text(element, "IsDisplaySeq")),
                IsListenResultView = IsTrue(Text(element, "IsListenResultView")),
                IsShowCaliperParam = NullableBool(Text(element, "IsShowCaliperParam")) ?? true,
                IsDisplayLabel = IsTrue(Text(element, "IsDisplayLabel")),
                DisplayLabel = Text(element, "DisplayLabel"),
                Entries = ParseSelectorEntries(element),
                ReadOnly = IsTrue(Text(element, "ReadOnly")),
                SubscribeInPopWindowEnable = NullableBool(Text(element, "SubscribeInPopWindowEnable")) ?? true,
                ButtonParam = Text(element, "ButtonParam")
            };
        }

        if (RangeKinds.Contains(kind))
        {
            var bounds = element.Element("Integers") ?? element.Element("Floats");
            return new RangeDeclarationElement(common)
            {
                RangeKind = kind,
                DefaultValue = Text(element, "DefaultValue"),
                MinValue = Text(element, "MinValue"),
                MaxValue = Text(element, "MaxValue"),
                Bounds = bounds is null
                    ? Array.Empty<ParameterDeclarationElement>()
                    : bounds.Elements().Select(item => ParseElement(item)).OfType<ParameterDeclarationElement>().ToArray()
            };
        }

        if (string.Equals(kind, "Expand", StringComparison.Ordinal))
        {
            return new ExpandDeclarationElement(common)
            {
                DefaultValue = Text(element, "DefaultValue"),
                CurValue = Text(element, "CurValue")
            };
        }

        if (string.Equals(kind, "ImageViewConfig", StringComparison.Ordinal))
        {
            return new ImageViewDeclarationElement(common)
            {
                BoundDisplayObject = Text(element.Element("BrigdgeSetter"), "OperationParams")
            };
        }

        if (string.Equals(kind, "Category", StringComparison.Ordinal))
        {
            return new CategoryDeclarationElement(common) { Elements = ParseItems(element) };
        }

        if (CommandKinds.Contains(kind))
        {
            var commandSetter = element.Element("CommandSetter");
            return new CommandDeclarationElement(common)
            {
                CommandKind = kind,
                DefaultValue = Text(element, "DefaultValue"),
                CurValue = Text(element, "CurValue"),
                NeedPopTip = IsTrue(Text(element, "NeedPopTip")),
                ToolTipMessage = Text(element, "ToolTipMessage"),
                MaxWidth = Text(element, "MaxWidth"),
                Operation = Text(commandSetter, "OperationName"),
                OperationParameters = Text(commandSetter, "OperationParams")
            };
        }

        return new UnmodelledDeclarationElement(common) { DeclaredKind = kind };
    }

    private static DeclarationCommon ParseCommon(XElement element, string name)
        => new()
        {
            Name = name,
            NameSpace = Text(element, "NameSpace"),
            DisplayName = Text(element, "DisplayName"),
            Description = Text(element, "Description"),
            AccessMode = Text(element, "AccessMode"),
            Visibility = Text(element, "Visibility"),
            CustomVisible = NullableBool(Text(element, "CustomVisible")) ?? true,
            SubscribeVisible = NullableBool(Text(element, "SubscribeVisible")) ?? true,
            SupportCommTrigger = IsTrue(Text(element, "SupportCommTrigger")),
            StayName = Text(element, "StayName"),
            GroupRunParamEnable = NullableBool(Text(element, "GroupRunParamEnable")) ?? true,
            PanVisible = NullableBool(Text(element, "PanVisible")) ?? true,
            AlgorithmIndex = Text(element, "AlgorithmIndex"),
            Triggers = ParseTriggers(element)
        };

    private static DeclarationTriggers ParseTriggers(XElement element)
    {
        var rules = new List<DeclarationTriggerRule>();
        foreach (var trigger in element.Element("Triggers")?.Elements() ?? Enumerable.Empty<XElement>())
        {
            var kind = trigger.Name.LocalName;
            if (string.Equals(kind, "Trigger", StringComparison.Ordinal))
            {
                var property = Text(trigger, "Property");
                var conditions = string.IsNullOrWhiteSpace(property)
                    ? Array.Empty<DeclarationCondition>()
                    : new[] { new DeclarationCondition(property, Text(trigger, "Value")) };
                rules.Add(new DeclarationTriggerRule(conditions, null, ParseSetters(trigger)));
                continue;
            }

            if (string.Equals(kind, "MultiTrigger", StringComparison.Ordinal))
            {
                var conditions = trigger.Element("Conditions")?.Elements("Condition")
                    .Select(condition => new DeclarationCondition(
                        Text(condition, "Property") ?? throw new InvalidDataException("触发条件缺少 Property。"),
                        Text(condition, "Value")))
                    .ToArray() ?? Array.Empty<DeclarationCondition>();
                rules.Add(new DeclarationTriggerRule(conditions, (string?)trigger.Attribute("LogicCondition"), ParseSetters(trigger)));
                continue;
            }

            throw new InvalidDataException($"未支持的触发元素：{kind}。");
        }

        var initers = ParseSetterCollection(element, "Initers");
        var externIniters = ParseSetterCollection(element, "ExternIniters");
        var deIniters = ParseSetterCollection(element, "DeIniters");

        return rules.Count == 0 && initers.Length == 0 && externIniters.Length == 0 && deIniters.Length == 0
            ? DeclarationTriggers.Empty
            : new DeclarationTriggers(rules.AsReadOnly(), initers, externIniters, deIniters);
    }

    private static IReadOnlyList<DeclarationSetter> ParseSetters(XElement trigger)
        => trigger.Element("Setters")?.Elements("Setter").Select(ParseSetter).ToArray()
           ?? Array.Empty<DeclarationSetter>();

    private static DeclarationSetter[] ParseSetterCollection(XElement element, string collection)
        => element.Element(collection)?.Elements("Setter").Select(ParseSetter).ToArray()
           ?? Array.Empty<DeclarationSetter>();

    private static DeclarationSetter ParseSetter(XElement setter)
        => new(
            Text(setter, "TargetName"),
            Text(setter, "OperationName") ?? throw new InvalidDataException("触发动作缺少 OperationName。"),
            Text(setter, "OperationParams"),
            Text(setter, "PropertyName"),
            Text(setter, "Value"));

    private static IReadOnlyList<EnumerationDeclarationEntry> ParseEnumerationEntries(XElement element)
        => element.Element("EnumEntrys")?.Elements()
            .Select(entry => new EnumerationDeclarationEntry(
                (string?)entry.Attribute("Name"),
                Text(entry, "Value"),
                Text(entry, "DisplayName"),
                Text(entry, "Description"),
                IsTrue(Text(entry, "IsImplemented"))))
            .ToArray() ?? Array.Empty<EnumerationDeclarationEntry>();

    /// <summary>形状模块开关：元素名以 <c>_ModuleEnable</c> 结尾的布尔子节点。</summary>
    private static IReadOnlyDictionary<string, bool> ParseShapeModuleEnable(XElement element)
    {
        var result = new Dictionary<string, bool>(StringComparer.Ordinal);
        foreach (var child in element.Elements())
        {
            if (!child.Name.LocalName.EndsWith("_ModuleEnable", StringComparison.Ordinal)) continue;
            result[child.Name.LocalName] = NullableBool(child.Value) ?? false;
        }
        return result;
    }

    private static IReadOnlyList<SelectorDeclarationEntry> ParseSelectorEntries(XElement element)
        => element.Element("EnumEntrys")?.Elements()
            .Select(entry => new SelectorDeclarationEntry(
                (string?)entry.Attribute("Name"),
                Text(entry, "Value"),
                Text(entry, "DisplayName"),
                Text(entry, "Description"),
                IsTrue(Text(entry, "IsImplemented"))))
            .ToArray() ?? Array.Empty<SelectorDeclarationEntry>();

    private static ParameterExecutionBottom ParseBottom(XElement root)
    {
        var left = ParseBottomItems(root.Element("BottomExcuteButtonsLeft"));
        var commands = ParseBottomItems(root.Element("BottomExcuteButtons"));
        return new ParameterExecutionBottom(left, commands);
    }

    private static IReadOnlyList<ParameterDeclarationElement> ParseBottomItems(XElement? owner)
    {
        if (owner is null) return Array.Empty<ParameterDeclarationElement>();

        var result = new List<ParameterDeclarationElement>();
        var index = 0;
        foreach (var child in owner.Elements())
        {
            var parsed = ParseElement(child) ?? ParseElement(child, AnonymousName(child, index));
            if (parsed is not null) result.Add(parsed);
            index++;
        }
        return result.AsReadOnly();
    }

    /// <summary>底部命令常常没有 Name，用动作参数或序号构成确定性身份（我方约定）。</summary>
    private static string AnonymousName(XElement element, int index)
    {
        var operationParams = Text(element.Element("CommandSetter"), "OperationParams");
        var kind = element.Name.LocalName;
        return string.IsNullOrWhiteSpace(operationParams) ? $"@{kind}#{index}" : $"@{kind}:{operationParams}";
    }

    private static string? Text(XElement? element, string child)
        => string.IsNullOrWhiteSpace(child) ? null : Text(element?.Element(child));

    private static string? Text(XElement? element)
    {
        var value = element?.Value.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }

    private static bool? NullableBool(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        null or "" => null,
        "true" or "1" => true,
        "false" or "0" => false,
        _ => null
    };

    private static bool IsTrue(string? value) => NullableBool(value) == true;

    private static bool IsFalse(string? value) => NullableBool(value) == false;
}
