using System.Globalization;

namespace SunEyeVision.Plugin.Contracts.ParameterDeclarations;

/// <summary>
/// 编译结果：一份参数页声明折算成平台现有的设置契约与呈现声明。
/// <paramref name="Deferred"/> 保留"已识别但本阶段不生成字段"的控件（折叠容器、显示行），
/// <paramref name="DeferredOperations"/> 保留尚未落到布局上的触发动作（可见性/清空/禁用等），
/// 两者都留痕，避免静默丢弃。
/// </summary>
public sealed record CompiledParameterPage(
    ToolSchema Schema,
    ToolPresentation Presentation,
    IReadOnlyList<ParameterDeclarationElement> Deferred,
    IReadOnlyList<DeclarationSetter> DeferredOperations,
    IReadOnlyDictionary<string, string?> DeclaredDefaults,
    /// <summary>原厂 <c>CustomVisible=false</c> 的字段：初始不可见，触发器可翻回。</summary>
    IReadOnlySet<string> InitiallyHidden);

/// <summary>
/// 把参数页声明编译成 <see cref="ToolSchema"/> + <see cref="ToolPresentation"/>。
/// 本阶段边界：只生成字段身份、类型、取值集合、默认值与区间配对；
/// 触发器语义（显隐/清空/禁用）全部留痕到 <see cref="CompiledParameterPage.DeferredOperations"/>，
/// 由控件族与触发器阶段（S3）接入，避免在布局能力不足时猜测组合语义。
/// </summary>
public static class ParameterDeclarationCompiler
{
    /// <summary>编译一份已展开组引用的声明。</summary>
    public static CompiledParameterPage Compile(
        ParameterDeclarationFile file,
        ParameterLocalization? localization = null,
        IReadOnlyDictionary<string, string?>? declaredDefaults = null)
    {
        ArgumentNullException.ThrowIfNull(file);
        var texts = localization ?? ParameterLocalization.Empty;

        var ports = new List<Port>();
        var fields = new List<FieldPresentation>();
        var deferred = new List<ParameterDeclarationElement>();
        var deferredOperations = new List<DeclarationSetter>();
        var initiallyHidden = new HashSet<string>(StringComparer.Ordinal);
        var portIds = new HashSet<string>(StringComparer.Ordinal);
        var order = 0;

        foreach (var tab in file.Tabs)
        {
            var page = texts.Resolve(tab.Name);
            foreach (var category in tab.Categories)
            {
                var section = texts.Resolve(category.DisplayName ?? category.Name);
                foreach (var element in ParameterGroupLibrary.Flatten(category.Elements))
                {
                    deferredOperations.AddRange(element.Triggers.Rules.SelectMany(rule => rule.Setters));
                    deferredOperations.AddRange(element.Triggers.Initers);
                    deferredOperations.AddRange(element.Triggers.ExternIniters);
                    deferredOperations.AddRange(element.Triggers.DeIniters);
                    if (!element.CustomVisible) initiallyHidden.Add(element.Name);

                    switch (element)
                    {
                        case ExpandDeclarationElement or ImageViewDeclarationElement:
                            deferred.Add(element);
                            break;

                        case GroupReferenceElement link:
                            throw new InvalidOperationException($"公共组 {link.GroupName} 尚未展开，不能编译。");

                        // 图像源选择：候选由宿主的图像来源清单注入（声明里只有取候选的操作），
                        // 编译成引用型图像输入行，不构造空取值集合。
                        case EnumerationDeclarationElement { Entries.Count: 0 } imageSource when IsHostSuppliedImageSource(imageSource):
                            CompileImageSource(imageSource, page, section, texts, ports, portIds, fields, ref order);
                            break;

                        // 其余候选由宿主注入的枚举（相机等）本阶段留痕。
                        case EnumerationDeclarationElement { Entries.Count: 0 } dynamicEnumeration:
                            deferred.Add(dynamicEnumeration);
                            break;

                        case SelectorDeclarationElement { Entries.Count: 0 } dynamicSelector:
                            deferred.Add(dynamicSelector);
                            break;

                        case RangeDeclarationElement range:
                            CompileRange(range, page, section, texts, ports, portIds, fields, ref order);
                            break;

                        case NumberDeclarationElement number:
                            CompileNumber(number, page, section, texts, ports, portIds, fields, ref order);
                            break;

                        case BooleanDeclarationElement boolean:
                            CompileBoolean(boolean, page, section, texts, ports, portIds, fields, ref order);
                            break;

                        case EnumerationDeclarationElement enumeration:
                            CompileEnumeration(enumeration, page, section, texts, ports, portIds, fields, ref order);
                            break;

                        // 形状/继承选择器需要原厂按钮式行控件，由控件族阶段接入，
                        // 本阶段留痕，不构造缺选项的半成品行。
                        case SelectorDeclarationElement selector:
                            deferred.Add(selector);
                            break;

                        case CategoryDeclarationElement:
                            // 已由 Flatten 摊平，不会到达这里。
                            break;

                        case UnmodelledDeclarationElement { DeclaredKind: "StringConfig" or "ColorConfig" or "FloatConfig" } displayOnly:
                            // 文本显示样式（内容/配色/字号）属于显示声明，不是算法参数。
                            deferred.Add(displayOnly);
                            break;

                        case UnmodelledDeclarationElement unmodelled:
                            throw new NotSupportedException(
                                $"声明控件 {unmodelled.DeclaredKind}（{unmodelled.Name}）尚未建模，不能编译成字段。");

                        default:
                            throw new NotSupportedException($"未知声明元素：{element.GetType().Name}（{element.Name}）。");
                    }
                }
            }
        }

        var presentation = new ToolPresentation(fields);
        var schema = new ToolSchema(ports, Array.Empty<Port>(), presentation);
        return new CompiledParameterPage(
            schema,
            presentation,
            deferred.AsReadOnly(),
            deferredOperations.AsReadOnly(),
            declaredDefaults ?? new Dictionary<string, string?>(StringComparer.Ordinal),
            initiallyHidden);
    }

    /// <summary>声明里以"取前置参数项 + IMAGE"注入候选的选择器，就是图像源行。</summary>
    private static bool IsHostSuppliedImageSource(EnumerationDeclarationElement element)
        => element.Triggers.Initers.Any(initer =>
            string.Equals(initer.OperationName, "GetFrontParamItemsOperation", StringComparison.Ordinal)
            && string.Equals(initer.OperationParams, "IMAGE", StringComparison.Ordinal));

    private static void CompileImageSource(
        EnumerationDeclarationElement element, string page, string section, ParameterLocalization texts,
        List<Port> ports, HashSet<string> portIds, List<FieldPresentation> fields, ref int order)
    {
        var type = TypeRef.ResourceOf(ResourceKind.Image);
        AddPort(ports, portIds, element.Name, type, choices: null,
            editModes: FieldEditModes.Constant | FieldEditModes.Reference);
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Image,
            DeclaredFieldTemplateKey.Reference, order++, type));
    }

    private static void CompileNumber(
        NumberDeclarationElement element, string page, string section, ParameterLocalization texts,
        List<Port> ports, HashSet<string> portIds, List<FieldPresentation> fields, ref int order)
    {
        var type = NumberType(element.NumericKind);
        AddPort(ports, portIds, element.Name, type, choices: null, editModes: EditModesOf(element));
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Scalar,
            element.NumericKind == "Integer" ? DeclaredFieldTemplateKey.Integer : DeclaredFieldTemplateKey.Float,
            order++, type));
    }

    private static void CompileBoolean(
        BooleanDeclarationElement element, string page, string section, ParameterLocalization texts,
        List<Port> ports, HashSet<string> portIds, List<FieldPresentation> fields, ref int order)
    {
        var type = TypeRef.ScalarOf(ScalarKind.Boolean);
        AddPort(ports, portIds, element.Name, type, choices: null, editModes: EditModesOf(element));
        var tips = element.SelectedTips is null && element.UnselectedTips is null
            ? null
            : new BooleanStateTips(
                texts.Resolve(element.SelectedTips, element.Name),
                texts.Resolve(element.UnselectedTips, element.Name));
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Scalar,
            tips is null ? DeclaredFieldTemplateKey.Boolean : DeclaredFieldTemplateKey.BooleanTips,
            order++, type, booleanTips: tips));
    }

    private static void CompileEnumeration(
        EnumerationDeclarationElement element, string page, string section, ParameterLocalization texts,
        List<Port> ports, HashSet<string> portIds, List<FieldPresentation> fields, ref int order)
    {
        var entries = element.Entries
            .Select(entry => (
                Code: NormalizeCode(entry.Value ?? entry.Name),
                Label: texts.Resolve(entry.DisplayName, entry.Name ?? entry.Value)))
            .ToArray();
        var choices = RequireChoices(element.Name, entries.Select(entry => entry.Code).ToArray());

        AddPort(ports, portIds, element.Name, TypeRef.ScalarOf(ScalarKind.Text), new TextChoiceConstraint(choices),
            editModes: EditModesOf(element));
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Choice,
            element.ElementKind == "EnumerationG" ? DeclaredFieldTemplateKey.ImageSource : DeclaredFieldTemplateKey.Enumeration,
            order++, TypeRef.ScalarOf(ScalarKind.Text), choices: choices, choiceLabels: Labels(entries)));
    }

    private static void CompileRange(
        RangeDeclarationElement range, string page, string section, ParameterLocalization texts,
        List<Port> ports, HashSet<string> portIds, List<FieldPresentation> fields, ref int order)
    {
        var bounds = range.Bounds.OfType<NumberDeclarationElement>().ToArray();
        if (bounds.Length != 2)
            throw new InvalidOperationException($"区间 {range.Name} 必须由两个端点组成，实际 {bounds.Length} 个。");

        var lower = bounds[0];
        var upper = bounds[1];
        var type = NumberType(lower.NumericKind);
        if (NumberType(upper.NumericKind) != type)
            throw new InvalidOperationException($"区间 {range.Name} 的两个端点类型不一致。");

        var isInteger = lower.NumericKind == "Integer";
        // 区间端点各自可订阅（原厂端点实现 ISubChild/ISubInfoCollection）。
        AddPort(ports, portIds, lower.Name, type, choices: null, editModes: EditModesOf(lower));
        AddPort(ports, portIds, upper.Name, type, choices: null, editModes: EditModesOf(upper));

        var pairMinimum = ParseNumber(range.MinValue) ?? ParseNumber(lower.MinValue);
        var pairMaximum = ParseNumber(range.MaxValue) ?? ParseNumber(upper.MaxValue);
        if (pairMinimum is null || pairMaximum is null)
            throw new InvalidOperationException($"区间 {range.Name} 缺少完整上下界，无法按成对区间呈现。");

        fields.Add(Presentation(
            lower, page, section, texts, FieldEditorKind.Scalar,
            isInteger ? DeclaredFieldTemplateKey.IntegerBettween : DeclaredFieldTemplateKey.FloatBettween,
            order++, type,
            pairWith: upper.Name, pairMinimum: pairMinimum, pairMaximum: pairMaximum,
            pairTitle: texts.Resolve(range.DisplayName ?? range.Name)));
        fields.Add(Presentation(
            upper, page, section, texts, FieldEditorKind.Scalar,
            isInteger ? DeclaredFieldTemplateKey.Integer : DeclaredFieldTemplateKey.Float,
            order++, type));
    }

    private static FieldPresentation Presentation(
        ParameterDeclarationElement element, string page, string section, ParameterLocalization texts,
        FieldEditorKind editor, string template, int order, TypeRef type,
        IReadOnlyList<string>? choices = null, IReadOnlyDictionary<string, string>? choiceLabels = null,
        BooleanStateTips? booleanTips = null,
        string? pairWith = null, double? pairMinimum = null, double? pairMaximum = null, string? pairTitle = null)
    {
        var numeric = element as NumberDeclarationElement;
        var layout = new FieldLayout(
            page,
            section,
            PairWith: pairWith,
            Minimum: numeric is null ? null : ParseNumber(numeric.MinValue),
            Maximum: numeric is null ? null : ParseNumber(numeric.MaxValue),
            DecimalPlaces: numeric is null ? 2 : numeric.NumericKind == "Integer" ? 0 : 2,
            Increment: numeric is null ? 1 : ParseNumber(numeric.IncValue) ?? 1,
            PairMinimum: pairMinimum,
            PairMaximum: pairMaximum,
            BooleanTips: booleanTips,
            PairDisplayName: pairTitle,
            // 原厂 CustomVisible 是"初始可见性"，由 VisibleOperation 改 CustomVisibleA 并可
            // ReOperate 还原（ParamTab/VisibleOperation.cs:25-35），不是永久隐藏；
            // 因此这里不映射 Abandon，初始隐藏清单由 CompiledParameterPage.InitiallyHidden 承载。
            Abandon: false);

        return new FieldPresentation(
            element.Name,
            texts.Resolve(element.DisplayName, element.Name),
            section,
            order,
            editor,
            choices,
            choiceLabels,
            template)
        {
            Layout = layout
        };
    }

    private static IReadOnlyDictionary<string, string> Labels((string Code, string Label)[] entries)
        => entries.GroupBy(entry => entry.Code, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Label, StringComparer.Ordinal);

    private static void AddPort(
        List<Port> ports, HashSet<string> portIds, string id, TypeRef type, TextChoiceConstraint? choices,
        FieldEditModes editModes = FieldEditModes.Constant)
    {
        if (!portIds.Add(id))
            throw new InvalidOperationException($"字段 {id} 被声明了两次。");
        ports.Add(new Port(id, type, EditModes: editModes, Choices: choices));
    }

    private static string[] RequireChoices(string field, string[] codes)
    {
        if (codes.Length == 0)
            throw new InvalidOperationException($"字段 {field} 没有任何可选取值。");
        if (codes.Any(string.IsNullOrWhiteSpace))
            throw new InvalidOperationException($"字段 {field} 存在空取值。");
        if (codes.Distinct(StringComparer.Ordinal).Count() != codes.Length)
            throw new InvalidOperationException($"字段 {field} 的取值重复：{string.Join(",", codes)}。");
        return codes;
    }

    /// <summary>
    /// 行级编辑模式：原厂 <c>NameValueItem.SubscribeVisible</c> 缺省 true，
    /// 由 <c>ValueBase.IsSub</c> 提供"常量/订阅"切换；为 false 时该行不可订阅。
    /// </summary>
    private static FieldEditModes EditModesOf(ParameterDeclarationElement element)
        => element.SubscribeVisible
            ? FieldEditModes.Constant | FieldEditModes.Reference
            : FieldEditModes.Constant;

    private static TypeRef NumberType(string kind) => kind == "Integer"
        ? TypeRef.ScalarOf(ScalarKind.Int64)
        : TypeRef.ScalarOf(ScalarKind.Float64);

    /// <summary>
    /// 原厂取值字面量混用十六进制与十进制，这里统一折成不变文化数字串。
    /// 依据：原厂 <c>EnumEntry.Value</c> 是 <c>int</c>（ParamTab/EnumEntry.cs:12-16），
    /// 说明原厂必须同时接受两种写法；具体基数转换在 <c>Hik.Xml</c>，<strong>未取证</strong>。
    /// </summary>
    internal static string NormalizeCode(string? literal)
    {
        var text = literal?.Trim();
        if (string.IsNullOrEmpty(text)) return string.Empty;
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            && long.TryParse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex))
            return hex.ToString(CultureInfo.InvariantCulture);
        if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
            return number.ToString(CultureInfo.InvariantCulture);
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var floating))
            return floating.ToString(CultureInfo.InvariantCulture);
        return text;
    }

    private static double? ParseNumber(string? literal)
    {
        var text = literal?.Trim();
        if (string.IsNullOrEmpty(text)) return null;
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            && long.TryParse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex))
            return hex;
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;
    }
}
