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
    IReadOnlySet<string> InitiallyHidden,
    /// <summary>
    /// 与 <see cref="FieldLayout.VisibleWhen"/> 相与的附加条件（原厂 MultiTrigger 的
    /// <c>CustomVisible=True</c> 门条件）：目标字段还要在其控制器本身可见时才可见。
    /// 平台层由 <c>DeclaredFieldsView</c> 的父条件承载，宿主组装参数页时按字段转发。
    /// </summary>
    IReadOnlyDictionary<string, IReadOnlyList<FieldCondition>> VisibilityGates,
    /// <summary>
    /// 原厂整数单选行（<c>RadioSelecter</c>/<c>RadioSelecter3</c>）的选项与槽位模板。
    /// 原厂 <c>CurValue</c> 是 <c>int</c>（ParamTab/RadioSelecter.cs:13-15），模板键来自类名
    /// （<c>NameValueItem.DisplayType =&gt; GetType().Name</c>，NameValueItem.cs:315-321），
    /// 因此槽位由声明类型决定、不按选项个数推导（<c>RadioSelecter3</c> 只有 2 个选项时仍是 5 槽模板）。
    /// </summary>
    IReadOnlyDictionary<string, DeclaredIntegerRadios> IntegerRadios,
    /// <summary>原厂底部命令组（Group.xml:2938-2979）：模板键即元素名，动作来自 CommandSetter。</summary>
    IReadOnlyList<DeclaredBottomCommand> BottomCommands);

/// <summary>底部命令项：原厂 CommandDeclarationElement 的呈现投影。</summary>
public sealed record DeclaredBottomCommand(
    string TemplateKey,
    string Name,
    string DisplayName,
    string? Operation,
    string? OperationParameters,
    bool InitiallyHidden);

/// <summary>整数单选行的一个选项：原厂 <c>EnumEntry.Value</c> 为 <c>int</c>，标签是显示名。</summary>
public sealed record DeclaredIntegerChoice(int Value, string Label);

/// <summary>整数单选行的编译结果：选项 + 是否 5 槽模板（原厂 <c>RadioSelecter3</c>）。</summary>
public sealed record DeclaredIntegerRadios(IReadOnlyList<DeclaredIntegerChoice> Choices, bool UseFiveSlotTemplate);

/// <summary>
/// 把参数页声明编译成 <see cref="ToolSchema"/> + <see cref="ToolPresentation"/>。
/// 本阶段边界：生成字段身份、类型、取值集合、默认值、区间配对与可见性条件；
/// 其余触发动作（清空/禁用/赋值/初始化）全部留痕到 <see cref="CompiledParameterPage.DeferredOperations"/>，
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
        var portTypes = new Dictionary<string, TypeRef>(StringComparer.Ordinal);
        var radios = new Dictionary<string, DeclaredIntegerRadios>(StringComparer.Ordinal);
        var noHeaderSections = new HashSet<string>(StringComparer.Ordinal);
        var order = 0;
        var visibility = CollectVisibility(file);
        // 原厂 RoiType 默认值在 Algorithm.xml 中整段注释，首项为 0（IMVSBlobFindModuAlgorithm.xml:331-338）；
        // AlgorithmTab 的 ROISelecter 节点本身没有 DefaultValue/CurValue。
        var defaults = declaredDefaults is null
            ? new Dictionary<string, string?>(StringComparer.Ordinal)
            : new Dictionary<string, string?>(declaredDefaults, StringComparer.Ordinal);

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
                    // 原厂 Category 级的 NoHeader（含 GroupLinkItem 引用的公共组）：分组仍存在但不显示标题行，
                    // 标记随字段下行到 ParameterPresentationSection，宿主不再需要按锚点字段猜。
                    if (category.NoHeader) noHeaderSections.Add(element.Name);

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
                            CompileImageSource(imageSource, page, section, texts, visibility, ports, portTypes, fields, ref order);
                            break;

                        // 其余候选由宿主注入的枚举（相机等）本阶段留痕。
                        case EnumerationDeclarationElement { Entries.Count: 0 } dynamicEnumeration:
                            deferred.Add(dynamicEnumeration);
                            break;

                        case RangeDeclarationElement range:
                            CompileRange(range, page, section, texts, visibility, ports, portTypes, fields, ref order);
                            break;

                        case NumberDeclarationElement number:
                            CompileNumber(number, page, section, texts, visibility, ports, portTypes, fields, ref order);
                            break;

                        case BooleanDeclarationElement boolean:
                            CompileBoolean(boolean, page, section, texts, visibility, ports, portTypes, fields, ref order);
                            break;

                        case EnumerationDeclarationElement enumeration:
                            CompileEnumeration(enumeration, page, section, texts, visibility, ports, portTypes, fields, ref order);
                            break;

                        // 整数单选框有现成的原厂行模板（2 槽 RadioSelecter / 5 槽 RadioSelecter3），
                        // 按声明编译成 Int64 字段 + 选项；形状/按钮选择器仍需按钮式行控件，本阶段留痕。
                        case SelectorDeclarationElement radio when RadioTemplateKey(radio.SelectorKind) is { } template:
                            CompileRadio(radio, template, page, section, texts, visibility, radios, ports, portTypes, fields, ref order);
                            break;

                        // 原厂 ButtonSelecter 是不透明字符串的「常量|订阅」行（ButtonSelecter.cs:32,84,59；
                        // FieldPresentation.cs 的 FieldEditorKind.Reference 即该形态），按引用行编译。
                        // ButtonSelecterAnaly 是另一个子类，绑定数据分析模块专用模板
                        // （DataAnalysisModuleControl/datatemplate/paramusercontroldatatemplate.xaml:58），
                        // 平台尚无该行模板，继续留痕，不冒充同类。
                        case SelectorDeclarationElement button when button.SelectorKind is "ButtonSelecter":
                            CompileButtonSelecter(button, page, section, texts, visibility, ports, portTypes, fields, ref order);
                            break;

                        // ROISelecter 与 RadioSelecter 同为普通节点：身份即 Name，模板键即类名。
                        // 原厂 ParamUserControl.xaml.cs:45-52 / UserTempConverter.cs:30-37。
                        case SelectorDeclarationElement roi when roi.SelectorKind is "ROISelecter" or "ROISelecter_Extern":
                            CompileRoiSelecter(roi, page, section, texts, visibility, ports, portTypes, fields, ref order);
                            if (!defaults.TryGetValue(roi.Name, out var roiDefault) || string.IsNullOrWhiteSpace(roiDefault))
                                defaults[roi.Name] = "0";
                            break;

                        // 剩余选择器（继承绘制控件、运行期候选为空的形态）留痕。
                        case SelectorDeclarationElement { Entries.Count: 0 } dynamicSelector:
                            deferred.Add(dynamicSelector);
                            break;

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

        // 原厂「更多/专家」是 <Expand> 折叠容器：用触发器点亮一组同级字段
        // （IMVSBlobFindModuAlgorithmTab.xml:546 的 Expand Name="Expert"），
        // 容器本身不渲染，因此把这组字段标成高级，参数页才与原厂分组一致。
        var folded = FoldedFields(file);
        for (var index = 0; index < fields.Count; index++)
        {
            if (fields[index].Layout is not { } layout) continue;
            var field = fields[index];
            var advanced = folded.Contains(field.FieldId) || layout.Advanced;
            var noHeader = noHeaderSections.Contains(field.FieldId) || layout.NoHeader;
            if (advanced == layout.Advanced && noHeader == layout.NoHeader) continue;
            fields[index] = new FieldPresentation(field.FieldId, field.DisplayName, field.Group, field.Order,
                field.Editor, field.ChoiceKeys, field.ChoiceLabels, field.DisplayType)
            { Layout = layout with { Advanced = advanced, NoHeader = noHeader } };
        }
        var presentation = new ToolPresentation(fields);
        var schema = new ToolSchema(ports, Array.Empty<Port>(), presentation);
        var gates = fields
            .Select(field => field.FieldId)
            .Where(id => visibility.TryGetValue(id, out var hint) && hint.Gates.Count > 0)
            .ToDictionary(id => id, id => visibility[id].Gates, StringComparer.Ordinal);
        return new CompiledParameterPage(
            schema,
            presentation,
            deferred.AsReadOnly(),
            deferredOperations.AsReadOnly(),
            defaults,
            initiallyHidden,
            gates,
            radios,
            CompileBottom(file.Bottom, texts));
    }

    /// <summary>折叠容器（原厂「更多/专家」）用触发器点亮的字段集合。</summary>
    private static IReadOnlySet<string> FoldedFields(ParameterDeclarationFile file)
    {
        var fields=new HashSet<string>(StringComparer.Ordinal);
        foreach(var tab in file.Tabs)
            foreach(var category in tab.Categories)
                foreach(var element in ParameterGroupLibrary.Flatten(category.Elements))
                    if(element is ExpandDeclarationElement)
                        foreach(var target in element.Triggers.Rules.SelectMany(rule=>rule.Setters))
                            if(target.TargetName is { Length: >0 } name) fields.Add(name);
        return fields;
    }

    private static IReadOnlyList<DeclaredBottomCommand> CompileBottom(ParameterExecutionBottom bottom, ParameterLocalization texts)
    {
        if (bottom.Commands.OfType<GroupReferenceElement>().Any())
            throw new InvalidOperationException("底部命令组尚未展开，不能编译。");
        var commands = new List<DeclaredBottomCommand>(bottom.Commands.Count);
        foreach (var element in bottom.Commands)
        {
            if (element is not CommandDeclarationElement command)
                throw new NotSupportedException($"底部命令 {element.Name}（{element.ElementKind}）尚未建模，不能编译成命令项。");
            commands.Add(new DeclaredBottomCommand(
                command.CommandKind,
                command.Name,
                texts.Resolve(command.DisplayName, command.Name),
                command.Operation,
                command.OperationParameters,
                !command.Common.CustomVisible));
        }
        return commands.AsReadOnly();
    }

    /// <summary>声明里以"取前置参数项 + IMAGE"注入候选的选择器，就是图像源行。</summary>
    private static bool IsHostSuppliedImageSource(EnumerationDeclarationElement element)
        => element.Triggers.Initers.Any(initer =>
            string.Equals(initer.OperationName, "GetFrontParamItemsOperation", StringComparison.Ordinal)
            && string.Equals(initer.OperationParams, "IMAGE", StringComparison.Ordinal));

    private static void CompileImageSource(
        EnumerationDeclarationElement element, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility, List<Port> ports, Dictionary<string, TypeRef> portTypes, List<FieldPresentation> fields, ref int order)
    {
        var type = TypeRef.ResourceOf(ResourceKind.Image);
        AddPort(ports, portTypes, element.Name, type, choices: null,
            editModes: FieldEditModes.Constant | FieldEditModes.Reference);
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Image,
            DeclaredFieldTemplateKey.Reference, order++, type,
            visible: visibility.GetValueOrDefault(element.Name)));
    }

    private static void CompileNumber(
        NumberDeclarationElement element, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility, List<Port> ports, Dictionary<string, TypeRef> portTypes, List<FieldPresentation> fields, ref int order)
    {
        var type = NumberType(element.NumericKind);
        // 原厂 Integer 的 CurValue/DefaultValue/MinValue/MaxValue/IncValue 都是 int
        // （Apps.XmlParser.ParamTab/Integer.cs:10-15），因此端口存储宽度是 32 位；
        // 引用行为（FirstItem…）只接受 Int32 目标，缺省会退成 Int64 而被拒绝。
        AddPort(ports, portTypes, element.Name, type, choices: null, editModes: EditModesOf(element),
            storage: element.NumericKind == "Integer" ? NumericStorage.Int32 : null);
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Scalar,
            element.NumericKind == "Integer" ? DeclaredFieldTemplateKey.Integer : DeclaredFieldTemplateKey.Float,
            order++, type, visible: visibility.GetValueOrDefault(element.Name)));
    }

    private static void CompileBoolean(
        BooleanDeclarationElement element, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility, List<Port> ports, Dictionary<string, TypeRef> portTypes, List<FieldPresentation> fields, ref int order)
    {
        var type = TypeRef.ScalarOf(ScalarKind.Boolean);
        AddPort(ports, portTypes, element.Name, type, choices: null, editModes: EditModesOf(element));
        var tips = element.SelectedTips is null && element.UnselectedTips is null
            ? null
            : new BooleanStateTips(
                texts.Resolve(element.SelectedTips, element.Name),
                texts.Resolve(element.UnselectedTips, element.Name));
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Scalar,
            tips is null ? DeclaredFieldTemplateKey.Boolean : DeclaredFieldTemplateKey.BooleanTips,
            order++, type, booleanTips: tips, visible: visibility.GetValueOrDefault(element.Name)));
    }

    private static void CompileEnumeration(
        EnumerationDeclarationElement element, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility, List<Port> ports, Dictionary<string, TypeRef> portTypes, List<FieldPresentation> fields, ref int order)
    {
        var entries = element.Entries
            .Select(entry => (
                Code: NormalizeCode(entry.Value ?? entry.Name),
                Label: texts.Resolve(entry.DisplayName, entry.Name ?? entry.Value)))
            .ToArray();
        var choices = RequireChoices(element.Name, entries.Select(entry => entry.Code).ToArray());

        AddPort(ports, portTypes, element.Name, TypeRef.ScalarOf(ScalarKind.Text), new TextChoiceConstraint(choices),
            editModes: EditModesOf(element));
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Choice,
            element.ElementKind == "EnumerationG" ? DeclaredFieldTemplateKey.ImageSource : DeclaredFieldTemplateKey.Enumeration,
            order++, TypeRef.ScalarOf(ScalarKind.Text), choices: choices, choiceLabels: Labels(entries),
            visible: visibility.GetValueOrDefault(element.Name)));
    }

    /// <summary>
    /// 原厂单选框的模板键 = 类名（<c>NameValueItem.DisplayType =&gt; GetType().Name</c>，NameValueItem.cs:315-321；
    /// <c>RadioSelecterEx2</c>/<c>RadioSelecterEx3</c> 显式覆写为对应模板，RadioSelecterEx2.cs:12、
    /// RadioSelecterEx3.cs:12）。模板槽位固定：RadioSelecter 2 槽、RadioSelecter3 5 槽
    /// （paramusercontroldatatemplate.xaml:1336-1372 / 1373-1852）。
    /// </summary>
    private static string? RadioTemplateKey(string selectorKind) => selectorKind switch
    {
        "RadioSelecter" or "RadioSelecterEx2" => "RadioSelecter",
        "RadioSelecter3" or "RadioSelecterEx3" => "RadioSelecter3",
        _ => null
    };

    private static void CompileRadio(
        SelectorDeclarationElement element, string template, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility,
        Dictionary<string, DeclaredIntegerRadios> radios,
        List<Port> ports, Dictionary<string, TypeRef> portTypes, List<FieldPresentation> fields, ref int order)
    {
        var useFiveSlot = string.Equals(template, "RadioSelecter3", StringComparison.Ordinal);
        var slots = useFiveSlot ? 5 : 2;
        if (element.Entries.Count == 0)
            throw new InvalidOperationException($"单选框 {element.Name} 没有声明任何选项。");
        if (element.Entries.Count > slots)
            throw new InvalidOperationException(
                $"单选框 {element.Name} 声明了 {element.Entries.Count} 个选项，超出原厂 {template} 的 {slots} 个槽位。");

        var choices = new List<DeclaredIntegerChoice>(element.Entries.Count);
        foreach (var entry in element.Entries)
        {
            // 原厂 RadioSelecter.CurValue 是 int（RadioSelecter.cs:13-15），选项取值同样按 32 位整数折算。
            var parsed = ParseNumber(entry.Value)
                ?? throw new InvalidOperationException($"单选框 {element.Name} 的选项取值 {entry.Value} 不是整数。");
            if (parsed != Math.Truncate(parsed) || parsed < int.MinValue || parsed > int.MaxValue)
                throw new InvalidOperationException($"单选框 {element.Name} 的选项取值 {entry.Value} 不是 32 位整数。");
            choices.Add(new DeclaredIntegerChoice(
                (int)parsed,
                texts.Resolve(entry.DisplayName, entry.Name ?? entry.Value ?? element.Name)));
        }
        if (choices.Select(choice => choice.Value).Distinct().Count() != choices.Count)
            throw new InvalidOperationException($"单选框 {element.Name} 的选项取值重复。");

        var type = TypeRef.ScalarOf(ScalarKind.Int64);
        // 原厂单选行模板只有单选按钮，没有订阅分支（paramusercontroldatatemplate.xaml:1336-1372），
        // 因此该字段只声明常量编辑，不因 SubscribeVisible 缺省而带引用通道。
        AddPort(ports, portTypes, element.Name, type, choices: null, editModes: FieldEditModes.Constant);
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Scalar, template,
            order++, type, visible: visibility.GetValueOrDefault(element.Name)));
        radios[element.Name] = new DeclaredIntegerRadios(choices.AsReadOnly(), useFiveSlot);
    }

    /// <summary>
    /// 形状选择器（原厂 ROISelecter）是单节点单模板，只登记一个整数参数行；
    /// 模板内部按 ROISelection 建形状按钮并写回该参数（ROISelecter.cs:1845-1849）。
    /// </summary>
    private static void CompileRoiSelecter(
        SelectorDeclarationElement element, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility, List<Port> ports, Dictionary<string, TypeRef> portTypes,
        List<FieldPresentation> fields, ref int order)
    {
        var type = TypeRef.ScalarOf(ScalarKind.Int64);
        AddPort(ports, portTypes, element.Name, type, choices: null,
            editModes: FieldEditModes.Constant, storage: NumericStorage.Int32);
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Scalar, DeclaredFieldTemplateKey.ROISelecter,
            order++, type, visible: visibility.GetValueOrDefault(element.Name)));
    }

    private static void CompileButtonSelecter(
        SelectorDeclarationElement element, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility, List<Port> ports, Dictionary<string, TypeRef> portTypes,
        List<FieldPresentation> fields, ref int order)
    {
        // 原厂 CurValue 是不透明字符串（ButtonSelecter.cs:32,84），在这里不做数值归一。
        // 取值列表由弹窗在运行期从前置节点/变量树取（IndexOpenSetter，ButtonSelecter.cs:36-41），
        // 因此端口不声明闭合取值集合。
        if (element.ReadOnly)
            throw new NotSupportedException(
                $"按钮选择器 {element.Name} 声明了 ReadOnly（ButtonSelecter.cs:30），当前平台行不支持只读文本，未接入。");
        if (!element.SubscribeInPopWindowEnable)
            throw new NotSupportedException(
                $"按钮选择器 {element.Name} 关闭了弹窗订阅（ButtonSelecter.cs:59），当前平台行不支持该形态，未接入。");

        var type = TypeRef.ScalarOf(ScalarKind.Text);
        AddPort(ports, portTypes, element.Name, type, choices: null,
            editModes: FieldEditModes.Constant | FieldEditModes.Reference);
        fields.Add(Presentation(
            element, page, section, texts, FieldEditorKind.Reference,
            DeclaredFieldTemplateKey.Reference, order++, type,
            visible: visibility.GetValueOrDefault(element.Name)));
    }

    private static void CompileRange(
        RangeDeclarationElement range, string page, string section, ParameterLocalization texts,
        IReadOnlyDictionary<string, FieldVisibilityHint> visibility, List<Port> ports, Dictionary<string, TypeRef> portTypes, List<FieldPresentation> fields, ref int order)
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
        // 原厂 ValueBettween 是 ISubChild 容器，真正参与订阅的是它暴露的 SubChildren（两个 Integer/Float）。
        // 本方为这两个子项各建一个端口，等价于原厂的子项身份；容器只提供 DisplayName/PairTitle 分组。
        var storage = isInteger ? NumericStorage.Int32 : (NumericStorage?)null;
        AddPort(ports, portTypes, lower.Name, type, choices: null, editModes: EditModesOf(lower), storage: storage);
        AddPort(ports, portTypes, upper.Name, type, choices: null, editModes: EditModesOf(upper), storage: storage);

        var pairMinimum = ParseNumber(range.MinValue) ?? ParseNumber(lower.MinValue);
        var pairMaximum = ParseNumber(range.MaxValue) ?? ParseNumber(upper.MaxValue);
        if (pairMinimum is null || pairMaximum is null)
            throw new InvalidOperationException($"区间 {range.Name} 缺少完整上下界，无法按成对区间呈现。");

        fields.Add(Presentation(
            lower, page, section, texts, FieldEditorKind.Scalar,
            isInteger ? DeclaredFieldTemplateKey.IntegerBettween : DeclaredFieldTemplateKey.FloatBettween,
            order++, type,
            pairWith: upper.Name, pairMinimum: pairMinimum, pairMaximum: pairMaximum,
            pairTitle: texts.Resolve(range.DisplayName ?? range.Name),
            visible: visibility.GetValueOrDefault(lower.Name)));
        fields.Add(Presentation(
            upper, page, section, texts, FieldEditorKind.Scalar,
            isInteger ? DeclaredFieldTemplateKey.Integer : DeclaredFieldTemplateKey.Float,
            order++, type, visible: visibility.GetValueOrDefault(upper.Name)));
    }


    /// <summary>
    /// 目标字段的可见性提示：控制器字段 + 允许出现的取值集合 + 控制器自身可见性门条件。
    /// 原厂语义是"同一控制器多取值 → 同一目标"（<c>Trigger.Value</c> 支持 <c>"|"</c>，Trigger.cs:125），
    /// 界面层的 <c>Meets</c> 已支持数组取值，因此这里合并成一个条件即可。
    /// </summary>
    private sealed record FieldVisibilityHint(
        string ControllerId, object[] Values, IReadOnlyList<FieldCondition> Gates, bool Negate = false);

    private static IReadOnlyDictionary<string, FieldVisibilityHint> CollectVisibility(ParameterDeclarationFile file)
    {
        var elements = file.Tabs
            .SelectMany(tab => tab.Categories)
            .SelectMany(category => ParameterGroupLibrary.Flatten(category.Elements))
            .Concat(file.Bottom.Commands)
            .ToArray();
        var byName = elements
            .GroupBy(element => element.Name, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var ranges = elements.OfType<RangeDeclarationElement>().ToArray();
        // 控制器身份必须落在本阶段真的编译成字段的元素上，否则条件无法求值（折叠容器、
        // 选择器、动态候选等控件仍在本阶段留痕，其下游显隐等控件族接入后再接）。
        var controllers = CompiledFieldNames(elements);

        // 目标 → (控制器, 取值, 是否需要控制器可见, 是否为隐藏动作)。同一目标的多条规则合并成一条条件。
        var collected = new Dictionary<string, (string Controller, List<object> Values, bool Gated, bool Negate)>(StringComparer.Ordinal);
        foreach (var element in elements)
        {
            if (!controllers.Contains(element.Name)) continue;
            foreach (var rule in element.Triggers.Rules)
            {
                var shows = SettersOf(rule, "VisibleOperation");
                var hides = SettersOf(rule, "HiddenOperation");
                // 与显隐无关的动作（赋值/清空/初始化/取候选）不属于本节，已整体留痕在 DeferredOperations。
                if (shows.Length + hides.Length == 0) continue;

                var term = ReadVisibilityTerm(element, rule, byName);
                // 原厂 Trigger.OnTrigger（Trigger.cs:118-144）：条件缺取值时属性变化即无条件应用。
                // 对 VisibleOperation 即"始终可见"，不需要条件。
                if (term is null)
                {
                    if (hides.Length == 0) continue;
                    throw new NotSupportedException(
                        $"字段 {hides[0]} 被无条件隐藏（无可比对的触发取值），编译期无法折算成可见性条件。");
                }
                if (hides.Length > 0 && term.Gated)
                    throw new NotSupportedException(
                        $"字段 {hides[0]} 的隐藏动作带 CustomVisible 门条件，该组合未取证，编译期不支持。");

                foreach (var target in shows) Add(target, element.Name, term, negate: false);
                foreach (var target in hides) Add(target, element.Name, term, negate: true);
            }
        }

        void Add(string target, string controller, VisibilityTerm term, bool negate)
        {
            // 原厂存在目标节点缺失的冗余动作（如 ScoreLimitEnable/RoiType），
            // 不造幽灵字段，动作本身仍留在 DeferredOperations。
            if (string.IsNullOrWhiteSpace(target) || !byName.ContainsKey(target)) return;

            if (collected.TryGetValue(target, out var existing))
            {
                if (!string.Equals(existing.Controller, controller, StringComparison.Ordinal))
                    throw new NotSupportedException(
                        $"字段 {target} 同时受 {existing.Controller} 与 {controller} 控制，编译期只支持单控制器。");
                if (existing.Gated != term.Gated || existing.Negate != negate)
                    throw new NotSupportedException(
                        $"字段 {target} 的可见性规则混用了显示/隐藏或带/不带 CustomVisible 门条件的写法，编译期不支持合并。");
                foreach (var value in term.Values)
                    if (!existing.Values.Contains(value)) existing.Values.Add(value);
                collected[target] = existing;
                return;
            }

            collected[target] = (controller, new List<object>(term.Values), term.Gated, negate);
        }

        // 取值数组按内容共享实例：范围两端的条件要按记录相等比较（DeclaredFieldsView 构造校验），
        // 数组元素逐个相等不够，必须是同一个数组实例。
        var sharedValues = new Dictionary<string, object[]>(StringComparer.Ordinal);
        object[] Intern(IEnumerable<object> values)
        {
            var list = values.ToArray();
            var key = string.Join('\u001f', list.Select(value => Convert.ToString(value, CultureInfo.InvariantCulture)));
            if (!sharedValues.TryGetValue(key, out var shared)) sharedValues[key] = shared = list;
            return shared;
        }

        var hints = collected.ToDictionary(
            pair => pair.Key,
            pair => new FieldVisibilityHint(
                pair.Value.Controller,
                Intern(pair.Value.Values),
                pair.Value.Gated
                    ? VisibleChain(pair.Value.Controller, collected, new HashSet<string>(StringComparer.Ordinal) { pair.Key }, Intern)
                    : Array.Empty<FieldCondition>(),
                pair.Value.Negate),
            StringComparer.Ordinal);

        // 区间容器（IntegerBettween/FloatBettween）的显隐落在整行上：容器条件同时写给两个端点，
        // 平台层要求范围两端共享同一活动条件（DeclaredFieldsView 构造校验）。
        foreach (var range in ranges)
        {
            if (!hints.TryGetValue(range.Name, out var hint)) continue;
            foreach (var bound in range.Bounds.OfType<NumberDeclarationElement>())
                hints.TryAdd(bound.Name, hint);
        }

        return hints;
    }

    /// <summary>
    /// 本阶段真的会编译成字段的元素名（含区间端点）。
    /// 只有这些身份能当可见性条件的控制器：控制器没编译成字段时条件无法求值，
    /// 写进呈现声明会被 <see cref="ToolPresentation.Validate"/> 拒绝。
    /// </summary>
    private static HashSet<string> CompiledFieldNames(IEnumerable<ParameterDeclarationElement> elements)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var element in elements)
        {
            switch (element)
            {
                case NumberDeclarationElement or BooleanDeclarationElement:
                    names.Add(element.Name);
                    break;
                case EnumerationDeclarationElement enumeration
                    when enumeration.Entries.Count > 0 || IsHostSuppliedImageSource(enumeration):
                    names.Add(element.Name);
                    break;
                case RangeDeclarationElement range:
                    foreach (var bound in range.Bounds.OfType<NumberDeclarationElement>())
                        names.Add(bound.Name);
                    break;
            }
        }
        return names;
    }

    private static string[] SettersOf(DeclarationTriggerRule rule, string operationName)
        => rule.Setters
            .Where(setter => string.Equals(setter.OperationName, operationName, StringComparison.Ordinal)
                && !string.IsNullOrWhiteSpace(setter.TargetName))
            .Select(setter => setter.TargetName!.Trim())
            .ToArray();

    /// <summary>
    /// 一个可见性条件折算结果。<c>Gated</c> 表示原厂 MultiTrigger 额外要求
    /// 控制器自身当前可见（<c>CustomVisible=True</c>，MultiTrigger.cs:137-140）。
    /// </summary>
    private sealed record VisibilityTerm(object[] Values, bool Gated);

    private static VisibilityTerm? ReadVisibilityTerm(
        ParameterDeclarationElement owner, DeclarationTriggerRule rule,
        IReadOnlyDictionary<string, ParameterDeclarationElement> elements)
    {
        if (rule.Conditions.Count == 0) return null;
        if (string.Equals(rule.LogicCondition?.Trim(), "or", StringComparison.OrdinalIgnoreCase))
            throw new NotSupportedException(
                $"字段 {owner.Name} 的可见性规则使用 or 组合，平台条件只支持相与（MultiTrigger.cs:146-162）。");
        if (rule.Conditions.Count > 1 && rule.Conditions.Count != 1 + rule.Conditions.Count(condition =>
                string.Equals(condition.Property, "CustomVisible", StringComparison.Ordinal)))
            throw new NotSupportedException(
                $"字段 {owner.Name} 的可见性规则含多个取值条件，平台条件只能表达单控制器（MultiTrigger.cs:102-160）。");

        var valueConditions = rule.Conditions
            .Where(condition => string.Equals(condition.Property, "CurValue", StringComparison.Ordinal))
            .ToArray();
        if (valueConditions.Length != 1)
            throw new NotSupportedException(
                $"字段 {owner.Name} 的可见性条件缺少 CurValue 取值，编译期无法折算。");

        var literal = valueConditions[0].Value;
        // 缺取值 = 属性变化即应用，没有取值限制（Trigger.cs:118-144）。
        if (string.IsNullOrWhiteSpace(literal)) return null;

        var gated = false;
        foreach (var condition in rule.Conditions)
        {
            if (ReferenceEquals(condition, valueConditions[0])) continue;
            if (!bool.TryParse(condition.Value?.Trim(), out var visible))
                throw new NotSupportedException(
                    $"字段 {owner.Name} 的 CustomVisible 条件取值 {condition.Value} 不是布尔。");
            // CustomVisible=False 等价于"仅在本控件隐藏时可见"，平台条件不支持取反。
            if (!visible)
                throw new NotSupportedException(
                    $"字段 {owner.Name} 的可见性规则要求控制器处于隐藏态，编译期不支持取反。");
            gated = true;
        }

        var values = literal
            .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(item => TypedValue(item, owner.Name, elements))
            .ToArray();
        return new VisibilityTerm(values, gated);
    }

    /// <summary>
    /// 折算"该字段当前可见"的完整条件链：自身可见性条件 + 自身门条件。
    /// 没有可见性规则的字段按 <c>CustomVisible</c> 初值判定：初始可见即无约束。
    /// 控制器由本阶段尚未迁移的控件（折叠容器、选择器）控制时无法折算门条件，
    /// 该门条件留待对应控件族接入（见台账 S3 待办），此处不造近似条件。
    /// </summary>
    private static IReadOnlyList<FieldCondition> VisibleChain(
        string elementName,
        IReadOnlyDictionary<string, (string Controller, List<object> Values, bool Gated, bool Negate)> collected,
        HashSet<string> visiting,
        Func<IEnumerable<object>, object[]> intern)
    {
        if (!collected.TryGetValue(elementName, out var hint))
            return Array.Empty<FieldCondition>();

        var chain = new List<FieldCondition> { new(hint.Controller, intern(hint.Values), hint.Negate) };
        if (!hint.Gated) return chain;
        if (!visiting.Add(elementName))
            throw new NotSupportedException($"字段 {elementName} 的可见性门条件形成环。");
        chain.AddRange(VisibleChain(hint.Controller, collected, visiting, intern));
        return chain;
    }

    /// <summary>按控制器字段的声明类型折算条件取值，确保与界面里存储的常量类型一致。</summary>
    private static object TypedValue(string literal, string controllerId, IReadOnlyDictionary<string, ParameterDeclarationElement> elements)
    {
        if (elements.TryGetValue(controllerId, out var controller))
        {
            switch (controller)
            {
                case BooleanDeclarationElement:
                    return bool.TryParse(literal.Trim(), out var flag)
                        ? flag
                        : throw new InvalidOperationException($"字段 {controllerId} 的条件取值 {literal} 不是布尔。");
                case NumberDeclarationElement number:
                    var parsed = ParseNumber(literal)
                        ?? throw new InvalidOperationException($"字段 {controllerId} 的条件取值 {literal} 不是数值。");
                    return number.NumericKind == "Integer" ? (long)parsed : parsed;
            }
        }
        return NormalizeCode(literal);
    }

    private static FieldPresentation Presentation(
        ParameterDeclarationElement element, string page, string section, ParameterLocalization texts,
        FieldEditorKind editor, string template, int order, TypeRef type,
        IReadOnlyList<string>? choices = null, IReadOnlyDictionary<string, string>? choiceLabels = null,
        BooleanStateTips? booleanTips = null,
        string? pairWith = null, double? pairMinimum = null, double? pairMaximum = null, string? pairTitle = null,
        FieldVisibilityHint? visible = null)
    {
        var numeric = element as NumberDeclarationElement;
        var layout = new FieldLayout(
            page,
            section,
            VisibleWhen: visible is null ? null : new FieldCondition(visible.ControllerId, visible.Values, visible.Negate),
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
        List<Port> ports, Dictionary<string, TypeRef> portTypes, string id, TypeRef type, TextChoiceConstraint? choices,
        FieldEditModes editModes = FieldEditModes.Constant, NumericStorage? storage = null)
    {
        if (!portTypes.TryAdd(id, type))
            throw new InvalidOperationException($"字段 {id} 被声明了两次。");
        ports.Add(new Port(id, type, Storage: storage, EditModes: editModes, Choices: choices));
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
