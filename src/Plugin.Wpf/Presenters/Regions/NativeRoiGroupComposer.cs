using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;

namespace SunEyeVision.Plugin.Wpf.Presenters.Regions;

/// <summary>ROI 组声明：工具只交字段名、模式和标签，行与控件由平台创建。</summary>
/// <summary>ROI 参数行：字段身份与显示标签，平台据此创建控件行。</summary>
public sealed record RoiParameterRow(string FieldId,string Label);

public sealed record RoiGroupComposerSpec
{
    /// <summary>检测方式字段（本地绘制 / 继承）。</summary>
    public required string ModeFieldId { get; init; }
    /// <summary>表示本地绘制的取值，其余取值按 <see cref="InheritedModes"/> 顺序解释为继承模式。</summary>
    public required string LocalModeValue { get; init; }
    public required IReadOnlyList<string> InheritedModes { get; init; }
    public string? RectangleSourceFieldId { get; init; }
    public string? AnnulusSourceFieldId { get; init; }
    public required IReadOnlyList<RoiParameterRow> RectangleParameterRows { get; init; }
    public required IReadOnlyList<RoiParameterRow> AnnulusParameterRows { get; init; }
    public string? AreaTypeFieldId { get; init; }
    public string? AreaTypeLabel { get; init; }
    public IReadOnlyList<NativeIntegerRadioChoice>? AreaTypeChoices { get; init; }
    public string? MaskImageFieldId { get; init; }
    public string? MaskImageLabel { get; init; }
    public string? OutputMaskFieldId { get; init; }
    public string? OutputMaskLabel { get; init; }
    public string? MaskSourceFieldId { get; init; }
    public string? MaskSourceLabel { get; init; }
    /// <summary>屏蔽区继承开关所在字段；读写由平台按该字段完成。</summary>
    public string? MaskInheritedFieldId { get; init; }
    public required string AttachAnchorFieldId { get; init; }
    public required string AttachSection { get; init; }
    /// <summary>继承模式在原厂页签中显示的选项。缺省保持 Blob/PixelCount 的四种模式。</summary>
    public IReadOnlyList<string>? InheritedModeLabels { get; init; }
    /// <summary>
    /// 页面档位到原厂四档序号的映射，与 <see cref="InheritedModes"/> 同序。
    /// 缺省（null）表示页面档位与四档一一对应。
    /// </summary>
    public IReadOnlyList<int>? InheritedModeSlots { get; init; }
    /// <summary>是否呈现 ROI 区域类型、掩膜输入和输出掩膜行。</summary>
    public bool ShowAreaType { get; init; } = true;
    public bool ShowMaskImage { get; init; } = true;
    public bool ShowOutputMask { get; init; } = true;
    /// <summary>仅保留原厂声明的矩形来源时关闭圆形来源行。</summary>
    public bool ShowAnnulusSource { get; init; } = true;
    /// <summary>是否显示原厂屏蔽区创建/屏蔽区行；不是所有工具的原厂基本页都包含它们。</summary>
    public bool ShowMaskGroup { get; init; } = true;
}

/// <summary>按声明装配 ROI 组：字段行、继承绑定、屏蔽区控件和插入位置都由平台决定。</summary>
public static class NativeRoiGroupComposer
{
    /// <summary>原厂 InheritWayGroup2 的四档：按矩形区域 / 按矩形参数 / 按圆形区域 / 按圆形参数。</summary>
    private static readonly IReadOnlyList<RoiInheritOptionDeclaration> DefaultInheritOptions = new[]
    {
        new RoiInheritOptionDeclaration(0, "By rectangle area"),
        new RoiInheritOptionDeclaration(1, "By rectangle parameter"),
        new RoiInheritOptionDeclaration(2, "By circle area"),
        new RoiInheritOptionDeclaration(3, "By circle parameter")
    };
    public static NativeRoiUiDraftControls Compose(DeclaredInputFieldsView inputs, RoiGroupComposerSpec spec,
        Action<string, FrameworkElement, string?> attach, Action<NativeRoiUiDraftControls>? observe = null)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(attach);

        Func<IReadOnlyList<DeclaredFieldRow>> Rows(IReadOnlyList<RoiParameterRow> rows)
            => () => rows.Select(row => inputs.ComposeInputEditor(row.FieldId, row.Label)).ToArray();

        DeclaredFieldRow Synthetic(string id, string label, TypeRef type, ParameterSetting value)
            => new(new Port(id, type, Required: false), label, value, _ => { });

        bool ReadMaskInherited() => spec.MaskInheritedFieldId is not { } maskId
            ? false
            : inputs.ReadUnpresentedInput(maskId) switch
            {
                UnsetSetting => false,
                ConstantSetting { Value: bool value } => value,
                _ => throw new ArgumentException("屏蔽区创建方式必须是固定值。")
            };
        void AcceptMaskInherited(bool value)
        {
            if (spec.MaskInheritedFieldId is { } maskId)
                inputs.WriteUnpresentedInput(maskId, new ConstantSetting(value));
        }

        int? ReadMode()
        {
            var value = inputs.ReadUnpresentedInput(spec.ModeFieldId) switch
            {
                UnsetSetting => spec.LocalModeValue,
                ConstantSetting { Value: string text } => text,
                _ => throw new ArgumentException("ROI 继承方式无效。")
            };
            if (string.Equals(value, spec.LocalModeValue, StringComparison.Ordinal)) return null;
            var index = -1;
            for (var position = 0; position < spec.InheritedModes.Count; position++)
                if (string.Equals(spec.InheritedModes[position], value, StringComparison.Ordinal)) { index = position; break; }
            return index < 0 ? throw new ArgumentException("未知的 ROI 继承方式: " + value) : index;
        }

        var inheritance = new NativeRoiInheritanceBinding(ReadMode, selected =>
            inputs.WriteUnpresentedInput(spec.ModeFieldId, new ConstantSetting(selected is null
                ? spec.LocalModeValue
                : spec.InheritedModes[selected.Value])),
            spec.RectangleSourceFieldId is { } rectangleId
                ? inputs.ComposeInputEditor(rectangleId, "Region")
                : Synthetic("roi.rectangle.hidden", "Region", TypeRef.ResourceOf(ResourceKind.Region), new UnsetSetting()),
            spec.AnnulusSourceFieldId is { } annulusId
                ? inputs.ComposeInputEditor(annulusId, "Region")
                : Synthetic("roi.annulus.hidden", "Region", TypeRef.ResourceOf(ResourceKind.Region), new UnsetSetting()),
            Rows(spec.RectangleParameterRows),
            Rows(spec.AnnulusParameterRows));

        // 行标题缺省取原厂 DisplayName 键（Group.xml 的 OutputMask / Mask Image / ROI Area Type），
        // 由语言资源解析；不写自拟中文文案（zh-cn.xaml:2470「输出掩膜」、:2812「掩膜图像」、:2811「ROI区域类型」）。
        string RowLabel(string? declared, string key)
            => !string.IsNullOrWhiteSpace(declared) ? declared
                : SunEyeVision.Plugin.Wpf.Native.Common.Localization.AppLocalizationService.GetLang(key) ?? key;

        var maskImage = spec.MaskImageFieldId is { } maskImageId
            ? inputs.ComposeInputEditor(maskImageId, RowLabel(spec.MaskImageLabel, "Mask Image"), imageSource: true)
            : null;
        var outputMask = spec.OutputMaskFieldId is { } outputMaskId
            ? inputs.ComposeInputEditor(outputMaskId, RowLabel(spec.OutputMaskLabel, "OutputMask"),
                defaultWhenUnset: new ConstantSetting(false), showClearButton: false)
            : null;
        var area = spec.AreaTypeFieldId is { } areaId
            ? inputs.ComposeInputEditor(areaId, RowLabel(spec.AreaTypeLabel, "ROI Area Type"),
                defaultWhenUnset: new ConstantSetting(0L),
                integerRadioOptions: new NativeIntegerRadioOptions(spec.AreaTypeChoices ?? Array.Empty<NativeIntegerRadioChoice>()))
            : null;
        var maskSource = spec.MaskSourceFieldId is { } maskSourceId
            ? inputs.ComposeInputEditor(maskSourceId, spec.MaskSourceLabel ?? "屏蔽区")
            : null;

        var controls = new NativeRoiUiDraftControls(inheritance, maskImage, area, outputMask, maskSource,
            ReadMaskInherited, AcceptMaskInherited, spec.ShowMaskGroup, spec.ShowAreaType,
            spec.ShowMaskImage, spec.ShowOutputMask, spec.ShowAnnulusSource, spec.InheritedModeLabels,
            spec.InheritedModeSlots ?? Enumerable.Range(0, spec.InheritedModes.Count).ToArray());
        try
        {
            attach(spec.AttachAnchorFieldId, controls, spec.AttachSection);
            // 回传装配结果：调用方（工具的页面装配器）需要这份引用挂接编辑宿主。
            observe?.Invoke(controls);
            return controls;
        }
        catch
        {
            controls.Dispose();
            throw;
        }
    }

    /// <summary>
    /// 按原厂 AssistGroup 声明创建普通节点行；容器生命周期归框架，工具只给稳定字段身份。
    /// </summary>
    public static NativeAssistUiDraftControls ComposeAssist(DeclaredInputFieldsView inputs,RoiAssistDeclaration spec)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(spec);
        var choices=spec.ModeChoices.Count==0
            ? new[]
            {
                new RoiChoiceDeclaration(0,"按信息"),new RoiChoiceDeclaration(1,"按点"),new RoiChoiceDeclaration(2,"按坐标")
            }
            : spec.ModeChoices;
        var mode=inputs.ComposeInputEditor(spec.ModeFieldId,"Choose Mode",defaultWhenUnset:new ConstantSetting(0L),
            integerRadioOptions:new NativeIntegerRadioOptions(choices.Select(choice=>
                new NativeIntegerRadioChoice((int)choice.Value,choice.Label)),useFiveSlotTemplate:true));
        var information=inputs.ComposeInputEditor(spec.PoseFieldId,"Fixture Info",referenceOnly:true);
        var sources=spec.Sources.Select(source=>(source.Mode,
            (Func<DeclaredFieldRow>)(()=>inputs.ComposeInputEditor(source.FieldId,source.Label,referenceOnly:true))));
        return new NativeAssistUiDraftControls(mode,information,sources);
    }

    /// <summary>
    /// 参数页入口：按工具声明装配 ROI 组并归位。工具只给 <see cref="RoiEditDeclaration"/> 与参数契约，
    /// 抑制重复行、生成规格、插入位置由平台决定（原厂 ROI 组同样由平台按 ROISelecter 数据建控件）。
    /// </summary>
    public static NativeRoiUiDraftControls ComposeForPage(DeclaredFieldsView fields, DeclaredInputFieldsView inputs,
        RoiEditDeclaration declaration, ToolSchema schema, string section,
        IReadOnlyDictionary<string,NativeIntegerRadioOptions>? integerRadios=null,
        IReadOnlyList<NativeIntegerRadioChoice>? areaTypeChoices=null,
        Action<NativeRoiUiDraftControls>? observe=null)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(section);

        if (declaration.SuppressedFieldIds.Count != 0) fields.SuppressFieldRows(declaration.SuppressedFieldIds);
        var anchor = declaration.AttachAnchorFieldId
            ?? throw new InvalidOperationException("ROI 声明没有挂接锚点字段，参数页不能按声明归位。");
        return ComposeForPage(inputs, declaration, schema, section, (_, content, group) =>
        {
            if (content is NativeRoiUiDraftControls controls)
                fields.AddAfterField(anchor, controls, followAnchorVisibility: false, insertBefore: declaration.AttachBefore);
            else
                fields.AddToGroup(group ?? section, content);
        }, integerRadios, areaTypeChoices, observe);
    }

    /// <summary>
    /// 参数页入口（挂接回调版）：行由调用方提供的 <paramref name="attach"/> 放进页面，
    /// 供 <see cref="Parameters.NativeStandardBasicPage"/> 或框架自动装配使用——
    /// 这样装配 ROI 组不再要求工具持有页面宿主，也不重复抑制/锚点逻辑。
    /// 调用方需把 <see cref="RoiEditDeclaration.SuppressedFieldIds"/> 一并列入待抑制行。
    /// </summary>
    public static NativeRoiUiDraftControls ComposeForPage(DeclaredInputFieldsView inputs,
        RoiEditDeclaration declaration, ToolSchema schema, string section,
        Action<string, FrameworkElement, string?> attach,
        IReadOnlyDictionary<string,NativeIntegerRadioOptions>? integerRadios=null,
        IReadOnlyList<NativeIntegerRadioChoice>? areaTypeChoices=null,
        Action<NativeRoiUiDraftControls>? observe=null)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(attach);
        ArgumentException.ThrowIfNullOrWhiteSpace(section);

        var anchor = declaration.AttachAnchorFieldId
            ?? throw new InvalidOperationException("ROI 声明没有挂接锚点字段，参数页不能按声明归位。");
        var label = declaration.AreaTypeLabelKey is { Length: >0 } key
            ? SunEyeVision.Plugin.Wpf.Native.Common.Localization.AppLocalizationService.GetLang(key)
            : null;
        var spec = SpecFrom(declaration, schema, anchor, section, integerRadios, areaTypeChoices, label);
        return Compose(inputs, spec, attach, observe);
    }

    /// <summary>把工具声明折算成 ROI 组规格：模式、来源、参数行与掩膜字段全部取自声明与参数页呈现。</summary>
    internal static RoiGroupComposerSpec SpecFrom(RoiEditDeclaration declaration, ToolSchema schema,
        string anchorFieldId, string section,
        IReadOnlyDictionary<string,NativeIntegerRadioOptions>? integerRadios=null,
        IReadOnlyList<NativeIntegerRadioChoice>? areaTypeChoices=null,
        string? areaTypeLabel=null)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(anchorFieldId);
        ArgumentException.ThrowIfNullOrWhiteSpace(section);
        var inheritance=declaration.Inheritance
            ??throw new InvalidOperationException("ROI 声明缺少继承规格，无法按声明自动组装。");
        var fields=(schema.Presentation?.Fields??Array.Empty<FieldPresentation>())
            .ToDictionary(field=>field.FieldId,StringComparer.Ordinal);

        // 行标签：参数页呈现优先；ROI 记录的成员在原厂由控件按成员名取语言资源，
        // 因此成员名本身就是标签键，取不到呈现时用它，不等于静默丢弃。
        string? OptionalLabel(string? fieldId)=>fieldId is not null
            &&fields.TryGetValue(fieldId,out var field)
            &&!string.IsNullOrWhiteSpace(field.DisplayName)?field.DisplayName:null;
        RoiParameterRow[] Rows(RoiFamilySpec family)=>family.Members
            .Select((member,index)=>new RoiParameterRow(RoiInheritanceMaterializer.LeafId(family,member),family.RowLabels[index]))
            .ToArray();
        NativeIntegerRadioChoice[]? Choices(string? fieldId)=>fieldId is not null
            &&integerRadios is not null
            &&integerRadios.TryGetValue(fieldId,out var radios)
            ?radios.Choices.ToArray()
            :null;
        // 原厂 InheritWayGroup（两档，按区域/按参数）、InheritWayGroup2（四档）与
        // InheritWayGroup3（两档，按圆形）都是同一个四档模型的不同子集；
        // 页面只出声明的那几档，档位序号决定显示哪组来源行。
        var allModes=new[]
        {
            inheritance.Rectangle.ModeValue,inheritance.Rectangle.ParametersModeValue,
            inheritance.Annulus.ModeValue,inheritance.Annulus.ParametersModeValue
        };
        var options=declaration.InheritOptions.Count==0
            ? DefaultInheritOptions
            :declaration.InheritOptions;
        var modes=options.Select(option=>allModes[option.Slot]).ToArray();
        var slots=options.Select(option=>option.Slot).ToArray();
        var labels=options.Select(option=>option.LabelKey).ToArray();

        return new RoiGroupComposerSpec
        {
            ModeFieldId=inheritance.ModeFieldId,
            LocalModeValue=inheritance.LocalMode,
            InheritedModes=modes,
            InheritedModeLabels=labels,
            InheritedModeSlots=slots,
            RectangleSourceFieldId=inheritance.Rectangle.SourceFieldId,
            AnnulusSourceFieldId=inheritance.Annulus.SourceFieldId,
            RectangleParameterRows=Rows(inheritance.Rectangle),
            AnnulusParameterRows=Rows(inheritance.Annulus),
            AreaTypeFieldId=declaration.AreaTypeFieldId,
            AreaTypeLabel=areaTypeLabel??OptionalLabel(declaration.AreaTypeFieldId),
            AreaTypeChoices=areaTypeChoices??Choices(declaration.AreaTypeFieldId),
            MaskImageFieldId=declaration.MaskImageFieldId,
            MaskImageLabel=OptionalLabel(declaration.MaskImageFieldId),
            OutputMaskFieldId=declaration.OutputMaskFieldId,
            OutputMaskLabel=OptionalLabel(declaration.OutputMaskFieldId),
            MaskSourceFieldId=declaration.MaskInheritance?.SourceFieldId,
            MaskSourceLabel=OptionalLabel(declaration.MaskInheritance?.SourceFieldId),
            MaskInheritedFieldId=declaration.MaskInheritance?.ModeFieldId,
            ShowAreaType=declaration.ShowAreaType,
            ShowMaskImage=declaration.ShowMaskImage,
            ShowOutputMask=declaration.ShowOutputMask,
            ShowMaskGroup=declaration.ShowMaskGroup,
            ShowAnnulusSource=declaration.ShowAnnulusSource,
            AttachAnchorFieldId=anchorFieldId,
            AttachSection=section
        };
    }
}
