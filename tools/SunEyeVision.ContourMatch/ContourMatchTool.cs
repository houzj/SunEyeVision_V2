using SunEyeVision.HalAdapter;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.ContourMatch.Runtime;

/// <summary>
/// 轮廓匹配（原件 <c>IMVSContourMatchModu</c>）的 Runtime 入口。一次调用只做一次同步形状模板匹配；
/// 调度、输入准备与资源生命周期属于宿主。
/// </summary>
public sealed class ContourMatchTool : IToolDefinition<ContourMatchSettings, ContourMatchOutput>,
    IToolSettingsFields, IToolCatalogProvider, IToolResultPresentationProvider, IToolResultDisplayProvider,
    IToolParameterBindingNames, IToolResourceFieldDeclarations, IToolKnownSettingsValidation, IToolRuntimeInitialization,
    IToolExecutionInputs, IToolManualReferenceSources, IToolResultOutlineDeclaration
{
    public const string Id = "ContourMatch";
    /// <summary>轮廓点出口（系统类型 IToolResultOutlineDeclaration）。</summary>
    public string OutlinePortId => ContourMatchSchema.OutlinePoints;
    /// <summary>结果视图与参数页共用的 ROI 编辑声明。</summary>
    public RoiEditDeclaration RoiEdit => ContourMatchRoi.RoiEdit;

    private static readonly ToolSchema ExecutionSchema = BuildExecutionSchema();
    private static readonly ResultProjectionDescriptor Projection = BuildProjection();

    public string ToolId => Id;
    public ToolCatalogDescriptor Catalog { get; } = new("轮廓匹配", "按学习轮廓模板在搜索区域内匹配形状相似的目标，输出匹配点、角度、分数与匹配框", "contour-match", "定位", 25, "DEFAULT");
    public ToolSchema SettingsSchema => ContourMatchFields.Schema;
    public IReadOnlyDictionary<string, string> ParameterBindingNames => ContourMatchFields.BindingNames;
    /// <summary>本工具没有图像/文件路径类设置：模板数据随设置内联，搜索区域以输入端口引用承载。</summary>
    public IReadOnlyList<ResourceFieldDeclaration> ResourceFields { get; } = Array.Empty<ResourceFieldDeclaration>();
    public ToolSchema ResultSchema { get; } = new(Array.Empty<Port>(), ContourMatchSchema.Outputs, outputDisplay: ContourMatchSchema.OutputDisplay,
        // 原厂 Data Record：Content="ModuleStatus:{0}MatchNum:{1} " Mapping="ModuStatus,MatchNum"
        // （IMVSContourMatchModuDisplay.xml 的 datarecord；逐目标记录走原厂 ArrayMatch，另批实现）。
        resultRecords: new[]
        {
            new ToolResultRecord("ModuleStatus:{0}MatchNum:{1} ",
                new[] { ContourMatchSchema.Status, ContourMatchSchema.Count })
        },
        // 原厂 Display.xml 的图像对象 Object Name="OutputMask"（语言包 zh-cn.xaml:1971
        // 「输出掩膜图像」）：全部匹配目标区域的并集栅格图，由「输出掩膜图像」开关控制，
        // 掩膜按 DisplayImageListDecorator.cs:269 排末尾。
        imageObjects: new[]
        {
            new ToolResultImageObject(ContourMatchSchema.Mask, "输出掩膜图像", isMask: true)
        });
    public ToolSchema DisplaySettingsSchema => ContourMatchResultDisplay.Schema;
    public ResultProjectionDescriptor ResultProjection => Projection;
    public ResultDisplayDescriptor? ResultDisplay => ContourMatchResultDisplay.Descriptor;
    public IReadOnlyList<ManualReferenceSource> ManualReferenceSources { get; } = BuildManualReferenceSources();

    public ToolSchema Describe() => ExecutionSchema;

    private static ToolSchema BuildExecutionSchema()
        => new(new[]
        {
            new Port(ContourMatchSchema.ImageInput, TypeRef.ResourceOf(ResourceKind.Image), EditModes: FieldEditModes.Reference),
            new Port(ContourMatchSchema.RoiInput, TypeRef.ResourceOf(ResourceKind.Region), Required: false, Nullable: true,
                EditModes: FieldEditModes.Reference),
            new Port(ContourMatchSchema.FixtureInput, FixtureDeclarations.Info, Required: false, Nullable: true,
                EditModes: FieldEditModes.Constant | FieldEditModes.Reference)
        }.Concat(ContourMatchSearchRois.Ports).Concat(ContourMatchRoi.Ports).Concat(ContourMatchFixtureControl.Ports), ContourMatchSchema.Outputs,
            new ToolPresentation(ExecutionInputPresentations(),
                toolOwnedInputFields: ContourMatchSearchRois.Ports.Select(port => port.Id)
                    .Concat(ContourMatchRoi.Ports.Select(port => port.Id))
                    .Concat(ContourMatchFixtureControl.Ports.Select(port => port.Id))),
            workflowImageInputId: ContourMatchSchema.ImageInput, outputDisplay: ContourMatchSchema.OutputDisplay,
            // 原件 IMVSContourMatchModuAlgorithmTab.xml 的 Tab_ROI Area 是一个 Category，
            // 声明出来平台才能把它当参数页分组（原厂 Category 与参数行同源）。
            roiGroups: new[] { ContourMatchRoi.Group });

    /// <summary>
    /// 按搜索区域来源二选一：Local 激活本地 ROI 文档字段，Inherited 优先使用上游 RoiInput；
    /// 未连接上游时由 Runtime 使用输入图像有效域，保持原厂全屏默认行为。
    /// </summary>
    public IReadOnlyList<string> SelectExecutionInputs(FieldSettings configuration)
    {
        var local = ContourMatchSearchRois.ReadMode(configuration) == ContourMatchSearchRois.Local;
        var inputs = new List<string>
        {
            ContourMatchSchema.ImageInput,
            ContourMatchSchema.FixtureInput
        };
        // 旧方案只持久化 search-source 时，必须把旧模式字段一并冻结，
        // 否则 SelectExecutionInputs 已选 Local，但运行时会因字段缺失回到默认 Inherited。
        if (!configuration.Declarations.ContainsKey(ContourMatchRoi.ModeId)
            || configuration.Read(ContourMatchRoi.ModeId) is UnsetSetting)
            inputs.Add(ContourMatchSearchRois.ModeId);
        if (local) inputs.Add(ContourMatchSearchRois.LocalId);
        else inputs.Add(ContourMatchSchema.RoiInput);
        // ROI 组合字段按原厂单组语义只激活当前模式的来源/参数；
        // Runtime 会把单 ROI Record/Scalar 物化为统一 ROI 文档后再建搜索域。
        inputs.AddRange(ContourMatchRoi.ActiveInputs(configuration, ContourMatchRoi.Ports));
        inputs.AddRange(ContourMatchFixtureControl.ActiveInputs(configuration, ContourMatchFixtureControl.Ports));
        return inputs.AsReadOnly();
    }

    private static IReadOnlyList<FieldPresentation> ExecutionInputPresentations()
        => new FieldPresentation[]
        {
            // 引用型资源输入走引用行（DeclaredParameterSchema.cs:293-295 的规则）：
            // 未设置时由引用态占位，不进组合槽；原件该行是 EnumerationG（图像源下拉），
            // 由 DeclaredInputFieldsView 的 UseImageSourceSelector 按 WorkflowImageInputId 挂载。
            // 此前用 ComposedSlot + AllowReference 让它渲染成「常量|引用」内联切换（多行文本框）。
            new(ContourMatchSchema.ImageInput, "输入图像", ContourMatchFields.ImageInputSection, 0, FieldEditorKind.Image, null, null, DeclaredFieldTemplateKey.Reference)
            {
                Layout = new FieldLayout(ContourMatchFields.BasicPage, ContourMatchFields.ImageInputSection)
            },
            // 输入ROI区域、位置修正均不在参数页单独成行：
            // 原厂基本页只有一组"ROI区域"（RoiSelectGroup/InheritWayGroup+AssistGroup），
            // 上游 Region 连线由 composer 的"ROI创建=继承"承载；位置修正由 Assist 组（修正信息行绑 FixtureInput 端口）承载。
        };

    private static IReadOnlyList<ManualReferenceSource> BuildManualReferenceSources()
    {
        var sources = ContourMatchSchema.Outputs
            .Select(port => new ManualReferenceSource(port.Id))
            .ToList();
        void Add(string port, params string[] path) => sources.Add(new ManualReferenceSource(port, path));

        foreach (var member in new[] { "element-id", "center-x", "center-y", "angle-degrees", "scale", "score", "match-point", "box", "region", "outline", "judgment-passed", "failed-limits" })
            Add(ContourMatchSchema.Rows, member);
        foreach (var member in new[] { "x", "y" }) Add(ContourMatchSchema.Rows, "box", "center", member);
        foreach (var member in new[] { "width", "height", "angle-degrees" }) Add(ContourMatchSchema.Rows, "box", member);
        foreach (var member in new[] { "x", "y" })
        {
            Add(ContourMatchSchema.OutputFixture, "reference", "point", member);
            Add(ContourMatchSchema.OutputFixture, "run", "point", member);
        }
        foreach (var member in new[] { "angle", "scale-x", "scale-y" })
        {
            Add(ContourMatchSchema.OutputFixture, "reference", member);
            Add(ContourMatchSchema.OutputFixture, "run", member);
        }
        foreach (var member in new[] { "x", "y" }) Add(ContourMatchSchema.DetectRoi, "center", member);
        foreach (var member in new[] { "width", "height", "angle-degrees" }) Add(ContourMatchSchema.DetectRoi, member);
        // 原件 MatchOutlinePoints 打包为 count + info{x,y,score,match-index}。
        Add(ContourMatchSchema.OutlinePoints, "count");
        foreach (var member in new[] { "x", "y", "score", "match-index" })
            Add(ContourMatchSchema.OutlinePoints, "info", member);
        return Array.AsReadOnly(sources.ToArray());
    }
    private static ResultProjectionDescriptor BuildProjection()
    {
        ResultColumnDescriptor Column(string key, string label, params string[] member)
            => new(key, label, new ResultFieldPath(ContourMatchSchema.Rows, member), DecimalPlaces: member[0] == "element-id" ? 0 : 2,
                Geometry: new(ContourMatchSchema.Rows, new[] { "match-point" }),
                GeometrySource: new(ContourMatchSchema.Rows, new[] { "region" }));
        // 原厂 ArrayMatch 列：原厂结果项是顶层数组（IMVSContourMatchModu.xml:92,113,114 的
        // MatchModelName/MatchScaleX/MatchScaleY 都是 IsArray="true"），按行取第 i 项
        // （ModuleDisplayDecorator.cs:1000）。
        ResultColumnDescriptor ArrayColumn(string portId, string label, int? decimalPlaces = 2)
            => new(portId, label, new ResultFieldPath(portId), DecimalPlaces: decimalPlaces,
                Geometry: new(ContourMatchSchema.Rows, new[] { "match-point" }),
                GeometrySource: new(ContourMatchSchema.Rows, new[] { "region" }),
                ArraySourcePortId: portId);
        // 原厂 IMVSContourMatchModu Display.xml 的 Result List：
        // Colume="MatchBoxCenterX,MatchBoxCenterY,MatchPointX,MatchPointY,MatchBoxAngle,
        //         MatchScale,MatchScaleX,MatchScaleY,MatchScore,MatchModelName"。
        // 本方按原厂 ScaleXStart/End、ScaleYStart/End 做各向异性搜索，
        // ScaleX/ScaleY 分别取 HALCON 的列尺度与行尺度（ContourMatchSession.cs:360-363,420）。
        // 模板名单模板，取训练样本名称。列名取自语言包 zh-cn.xaml:2196/2197/8797。
        var columns = new[]
        {
            Column("box-center-x", "匹配框中心X", "box", "center", "x"),
            Column("box-center-y", "匹配框中心Y", "box", "center", "y"),
            Column("center-x", "匹配点X", "center-x"),
            Column("center-y", "匹配点Y", "center-y"),
            Column("box-angle", "匹配框角度", "box", "angle-degrees"),
            Column("scale", "缩放", "scale"),
            ArrayColumn(ContourMatchSchema.ScaleX, "尺度X"),
            ArrayColumn(ContourMatchSchema.ScaleY, "尺度Y"),
            Column("score", "匹配分数", "score"),
            ArrayColumn(ContourMatchSchema.ModelName, "匹配模板名称", null)
        };
        var projection = new ResultProjectionDescriptor(ResultProjectionKind.StandardTable, ResultCardinality.Many,
            columns, new ResultFieldPath(ContourMatchSchema.Rows), "element-id");
        var errors = projection.Validate(new ContourMatchTool().ResultSchema);
        if (errors.Count != 0)
            throw new InvalidOperationException("ContourMatch 结果投影声明无效：" + string.Join("；", errors.Select(error => error.Message)));
        ContourMatchResultDisplay.Descriptor.Validate(new ContourMatchTool().ResultSchema);
        return projection;
    }

    public IReadOnlyList<Diagnostic> Validate(ContourMatchSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.Validate();
    }

    public ToolCapabilities Capabilities() => new(new[] { "halcon" });

    public void InitializeRuntime() => HalconPlatform.Initialise();

    public IToolSession<ContourMatchSettings, ContourMatchOutput> CreateSession() => new ContourMatchSession();

    public InputValues ReadSettings(object settings)
        => ContourMatchFields.Read(settings as ContourMatchSettings ?? throw new ArgumentException("ContourMatchSettings is required.", nameof(settings)));

    public object MaterializeSettings(InputValues values) => ContourMatchFields.Materialize(values);

    public InputValues CreateDisplaySettings() => ContourMatchResultDisplay.Defaults();

    public ResultDisplayAppearance CaptureResultDisplay(FieldSettings displayFields)
    {
        ArgumentNullException.ThrowIfNull(displayFields);
        return ContourMatchResultDisplay.Capture(displayFields);
    }

    /// <summary>已知设置的显式校验：范围越界在准入时给出明确诊断。</summary>
    public IReadOnlyList<Diagnostic> ValidateKnownSettings(FieldSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var errors = new List<Diagnostic>();
        foreach (var spec in ContourMatchFields.All)
        {
            var id = spec.Id;
            if (settings.Read(id) is not ConstantSetting constant) continue;
            if (constant.Value is long integer)
            {
                if (spec.Minimum is { } minimum && integer < minimum)
                    errors.Add(new("CONTOURMATCH_SETTINGS_INVALID", spec.Label + "低于允许范围。", id));
                if (spec.Maximum is { } maximum && integer > maximum)
                    errors.Add(new("CONTOURMATCH_SETTINGS_INVALID", spec.Label + "超出允许范围。", id));
            }
            else if (constant.Value is double number)
            {
                if (!double.IsFinite(number) || spec.Minimum is { } minimum && number < minimum || spec.Maximum is { } maximum && number > maximum)
                    errors.Add(new("CONTOURMATCH_SETTINGS_INVALID", spec.Label + "超出允许范围。", id));
            }
        }
        return errors.AsReadOnly();
    }
}

