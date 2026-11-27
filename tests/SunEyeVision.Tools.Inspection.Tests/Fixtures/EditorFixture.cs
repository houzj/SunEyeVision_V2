using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Wpf.Adapters.References;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.ContourMatch.Runtime;
using SunEyeVision.Tool.GrayMatch.Runtime;
using SunEyeVision.Tool.MarkFind.Runtime;
using SunEyeVision.Tool.BlobLabels.Runtime;
using SunEyeVision.Tool.PixelCount.Runtime;
using SunEyeVision.Tool.IntensityMeasure.Runtime;
using SunEyeVision.Tool.ColorExtract.Runtime;
using SunEyeVision.Tool.DivideImage.Runtime;

namespace SunEyeVision.Tools.Inspection.Tests.Fixtures;

/// <summary>
/// 参数页/结果页契约测试的编辑器夹具。
///
/// 这些逻辑此前放在生产代码的 <c>*DesignData.cs</c> 里（Visual Studio 设计器用），
/// 导致生产代码承担测试职责——改字段要同步改夹具、删代码要担心测试。
/// 夹具归测试项目后，生产代码只剩运行期路径。
///
/// 构造方式与运行期一致：真实 Tool + 真实声明链，不创建文档、执行会话或原生资源。
/// </summary>
internal static class EditorFixture
{
    /// <summary>轮廓匹配：输入区锚定图像源分组，特征模板页由整页内容独占。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) ContourMatch()
    {
        var tool = new ContourMatchTool();
        var draft = new ContourMatchDraft(tool);
        var schema = tool.Describe();
        var image = new DeclaredReferenceCandidate("图像源 · 图像", "sample-image", "sample-workflow",
            new Port("output.image", TypeRef.ResourceOf(ResourceKind.Image)), Array.Empty<string>());
        var region = new DeclaredReferenceCandidate("上游工具 · 区域", "sample-region", "sample-workflow",
            new Port("output.region", TypeRef.ResourceOf(ResourceKind.Region)), Array.Empty<string>());
        var inputDraft = new FieldSettingsDraft(schema, new FieldSettings(schema.Inputs, new Dictionary<string, ParameterSetting>
        {
            [ContourMatchSchema.ImageInput] = new ReferenceSetting(image.Reference(BindingSelection.All)),
            [ContourMatchSchema.RoiInput] = new ReferenceSetting(region.Reference(BindingSelection.All))
        }));
        var inputs = new DeclaredInputFieldsView(schema, port => inputDraft.CaptureFields().Read(port.Id),
            (port, value) => inputDraft.ApplyFields(new Dictionary<string, ParameterSetting> { [port.Id] = value }, _ => { }),
            new ReferenceFieldOptions(port => port.Id switch
            {
                ContourMatchSchema.ImageInput => new ReferenceCandidates(new[] { image }, Array.Empty<DeclaredReferenceCandidate>()),
                ContourMatchSchema.RoiInput => new ReferenceCandidates(new[] { region }, Array.Empty<DeclaredReferenceCandidate>()),
                _ => ReferenceCandidates.Empty
            }));
        // 与宿主完全一致（RuntimeNodeConfigurationControl:246-277）：
        // InputSection 传输入 presentation 的 Page；输入视图走工厂懒建；
        // CompositionMode=FlatNative 会把输入行用 TakeField 移出输入视图、归入设置页分组，
        // 因此不能再假设输入视图里存在 input.image 行。
        return (draft, new ToolSettingsViewOptions(ReferenceOptions: ReferenceFieldOptions.Empty,
            InputSection: ContourMatchFields.BasicPage,
            InputContentFactory: _ => inputs,
            InputPlacements: NativeInputPlacementMap.FromSchemas(schema, tool.SettingsSchema),
            ToolOwnedInputFields: schema.Presentation?.ToolOwnedInputFields,
            CompositionMode: InputCompositionMode.FlatNative));
    }

    /// <summary>灰度匹配：输入区锚定模板分组。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) GrayMatch()
    {
        var tool = new GrayMatchTool();
        var draft = new GrayMatchDraft(tool);
        var schema = tool.Describe();
        var image = new DeclaredReferenceCandidate("图像源 · 图像", "sample-image", "sample-workflow",
            new Port("output.image", TypeRef.ResourceOf(ResourceKind.Image)), Array.Empty<string>());
        var region = new DeclaredReferenceCandidate("上游工具 · 区域", "sample-region", "sample-workflow",
            new Port("output.region", TypeRef.ResourceOf(ResourceKind.Region)), Array.Empty<string>());
        var inputDraft = new FieldSettingsDraft(schema, new FieldSettings(schema.Inputs, new Dictionary<string, ParameterSetting>
        {
            [GrayMatchSchema.ImageInput] = new ReferenceSetting(image.Reference(BindingSelection.All)),
            [GrayMatchSchema.RoiInput] = new ReferenceSetting(region.Reference(BindingSelection.All))
        }));
        var inputs = new DeclaredInputFieldsView(schema, port => inputDraft.CaptureFields().Read(port.Id),
            (port, value) => inputDraft.ApplyFields(new Dictionary<string, ParameterSetting> { [port.Id] = value }, _ => { }),
            new ReferenceFieldOptions(port => port.Id switch
            {
                GrayMatchSchema.ImageInput => new ReferenceCandidates(new[] { image }, Array.Empty<DeclaredReferenceCandidate>()),
                GrayMatchSchema.RoiInput => new ReferenceCandidates(new[] { region }, Array.Empty<DeclaredReferenceCandidate>()),
                _ => ReferenceCandidates.Empty
            }));
        // 与宿主一致（RuntimeNodeConfigurationControl:246-277）：InputSection 传输入 presentation 的 Page，
        // FlatNative 会把输入行 TakeField 移出输入视图归入设置页分组。
        return (draft, new ToolSettingsViewOptions(ReferenceOptions: ReferenceFieldOptions.Empty,
            InputSection: GrayMatchFields.BasicPage,
            InputContentFactory: _ => inputs,
            InputPlacements: NativeInputPlacementMap.FromSchemas(schema, tool.SettingsSchema),
            ToolOwnedInputFields: schema.Presentation?.ToolOwnedInputFields,
            CompositionMode: InputCompositionMode.FlatNative));
    }

    // ---------------- 统一 fixture：按宿主路径（FlatNative + 工厂 + 放置映射）构造 ----------------

    /// <summary>
    /// 参数页结构断言用的统一夹具。与宿主完全一致（RuntimeNodeConfigurationControl:246-277）：
    /// InputSection 传输入 presentation 的 Page；输入视图走工厂懒建；
    /// FlatNative 会把输入行 TakeField 移出输入视图、归入设置页分组。
    /// 输入行只建工作流图像输入一项，其余输入端口按未设置处理。
    /// </summary>
    private static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) Structural(
        IToolDefinition tool, string page)
    {
        var schema = tool.Describe();
        var settingsSchema = ((IToolSettingsFields)tool).SettingsSchema;
        var imageId = schema.WorkflowImageInputId
            ?? throw new InvalidOperationException("夹具要求工具声明工作流图像输入。");
        var image = new DeclaredReferenceCandidate("图像源 · 图像", "sample-image", "sample-workflow",
            new Port("output.image", TypeRef.ResourceOf(ResourceKind.Image)), Array.Empty<string>());
        var inputDraft = new FieldSettingsDraft(schema, new FieldSettings(schema.Inputs,
            new Dictionary<string, ParameterSetting>
            {
                [imageId] = new ReferenceSetting(image.Reference(BindingSelection.All))
            }));
        var inputs = new DeclaredInputFieldsView(schema,
            port => inputDraft.CaptureFields().Read(port.Id),
            (port, value) => inputDraft.ApplyFields(
                new Dictionary<string, ParameterSetting> { [port.Id] = value }, _ => { }),
            new ReferenceFieldOptions(port => port.Id == imageId
                ? new ReferenceCandidates(new[] { image }, Array.Empty<DeclaredReferenceCandidate>())
                : ReferenceCandidates.Empty));
        return (new EditorDraft(tool), new ToolSettingsViewOptions(
            ReferenceOptions: ReferenceFieldOptions.Empty,
            InputSection: page,
            InputContentFactory: _ => inputs,
            InputPlacements: NativeInputPlacementMap.FromSchemas(schema, settingsSchema),
            ToolOwnedInputFields: schema.Presentation?.ToolOwnedInputFields,
            CompositionMode: InputCompositionMode.FlatNative));
    }

    /// <summary>标记查找：特征模型页承载输入。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) MarkFind()
        => Structural(new MarkFindTool(), "基本参数");

    /// <summary>斑点标签：图像输入页。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) BlobLabels()
        => Structural(new BlobLabelsTool(), "基本参数");

    /// <summary>像素统计：图像输入页。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) PixelCount()
        => Structural(new PixelCountTool(), "基本参数");

    /// <summary>亮度测量：图像输入页。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) IntensityMeasure()
        => Structural(new IntensityMeasureTool(), "基本参数");

    /// <summary>颜色提取：图像输入页。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) ColorExtract()
        => Structural(new ColorExtractTool(), "基本参数");

    /// <summary>划片拆分：图像输入页（走 NativeStandardBasicPage 组合）。</summary>
    internal static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) DivideImage()
        => Structural(new DivideImageTool(), "基本参数");

    /// <summary>
    /// 与工具无关的设置草稿：EditorSchema（设置 + 显示字段合并）+ 声明默认值。
    /// 原型见 ContourMatchDraft / GrayMatchDraft；两者只差 Settings 类型，
    /// IToolDefinition.CreateSettings() 已消除该差异。
    /// </summary>
    private sealed class EditorDraft : IToolSettingsDraft
    {
        private readonly FieldSettingsDraft _draft;
        private readonly IToolDefinition _tool;

        internal EditorDraft(IToolDefinition tool)
        {
            _tool = tool;
            var schema = ResultDisplayFields.EditorSchema(tool);
            var values = ((IToolSettingsFields)tool).ReadSettings(tool.CreateSettings()).CopyValues()
                .Concat(((IToolDisplaySettingsProvider)tool).CreateDisplaySettings().CopyValues())
                .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value), StringComparer.Ordinal);
            _draft = new(schema, new FieldSettings(schema.Inputs, values));
        }

        public ToolSchema Schema => _draft.Schema;
        public long Revision => _draft.Revision;
        public FieldSettings CaptureFields() => _draft.CaptureFields();
        public FieldSettings CaptureValidatedFields() => _draft.CaptureValidatedFields();

        public void ApplyFields(IReadOnlyDictionary<string, ParameterSetting> changes, Action<FieldSettings> acceptCandidate)
            => _draft.ApplyFields(changes, acceptCandidate);
    }

    private sealed class ContourMatchDraft : IToolSettingsDraft
    {
        private readonly FieldSettingsDraft _draft;
        private readonly ContourMatchTool _tool;

        internal ContourMatchDraft(ContourMatchTool tool)
        {
            _tool = tool;
            var schema = ResultDisplayFields.EditorSchema(tool);
            var values = ((IToolSettingsFields)tool).ReadSettings(new ContourMatchSettings()).CopyValues()
                .Concat(tool.CreateDisplaySettings().CopyValues())
                .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value), StringComparer.Ordinal);
            _draft = new(schema, new FieldSettings(schema.Inputs, values));
        }

        public ToolSchema Schema => _draft.Schema;
        public long Revision => _draft.Revision;
        public FieldSettings CaptureFields() => _draft.CaptureFields();

        public FieldSettings CaptureValidatedFields()
        {
            var fields = _draft.CaptureValidatedFields();
            if (fields.Capture().Values.Any(value => value is ReferenceSetting)) return fields;
            var settings = ((IToolSettingsFields)_tool).MaterializeSettings(
                fields.Select(_tool.SettingsSchema.Inputs).Materialize(new Dictionary<string, object?>()));
            var errors = ((IToolDefinition)_tool).Validate(settings);
            if (errors.Count != 0) throw new ArgumentException(string.Join("；", errors.Select(error => error.Message)));
            return fields;
        }

        public void ApplyFields(IReadOnlyDictionary<string, ParameterSetting> changes, Action<FieldSettings> acceptCandidate)
            => _draft.ApplyFields(changes, acceptCandidate);
    }

    private sealed class GrayMatchDraft : IToolSettingsDraft
    {
        private readonly FieldSettingsDraft _draft;
        private readonly GrayMatchTool _tool;

        internal GrayMatchDraft(GrayMatchTool tool)
        {
            _tool = tool;
            var schema = ResultDisplayFields.EditorSchema(tool);
            var values = ((IToolSettingsFields)tool).ReadSettings(new GrayMatchSettings()).CopyValues()
                .Concat(tool.CreateDisplaySettings().CopyValues())
                .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value), StringComparer.Ordinal);
            _draft = new(schema, new FieldSettings(schema.Inputs, values));
        }

        public ToolSchema Schema => _draft.Schema;
        public long Revision => _draft.Revision;
        public FieldSettings CaptureFields() => _draft.CaptureFields();

        public FieldSettings CaptureValidatedFields()
        {
            var fields = _draft.CaptureValidatedFields();
            if (fields.Capture().Values.Any(value => value is ReferenceSetting)) return fields;
            var settings = ((IToolSettingsFields)_tool).MaterializeSettings(
                fields.Select(_tool.SettingsSchema.Inputs).Materialize(new Dictionary<string, object?>()));
            var errors = ((IToolDefinition)_tool).Validate(settings);
            if (errors.Count != 0) throw new ArgumentException(string.Join("；", errors.Select(error => error.Message)));
            return fields;
        }

        public void ApplyFields(IReadOnlyDictionary<string, ParameterSetting> changes, Action<FieldSettings> acceptCandidate)
            => _draft.ApplyFields(changes, acceptCandidate);
    }
}
