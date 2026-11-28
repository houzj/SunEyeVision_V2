using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
namespace SunEyeVision.Plugin.Wpf.Presenters.Regions;

/// <summary>
/// 按工具声明生成 ROI 组规格，对应原厂「ROISelecter 数据对象 + 平台模板渲染」的分工：
/// 工具只给声明（字段身份、组、继承规格），行标签取参数页呈现，选项取原厂单选声明。
/// 缺必需标签时直接报错，不静默填空。
/// </summary>
public static class RoiGroupComposerSpecFactory
{
    public static RoiGroupComposerSpec From(
        RoiEditDeclaration declaration,
        ToolSchema schema,
        string anchorFieldId,
        string section,
        IReadOnlyDictionary<string,NativeIntegerRadioOptions>? integerRadios=null,
        // 区域类型的选项来自原厂 ROIAreaType 的 EnumEntry；本方 ROI 端口与原厂控件名尚未统一，
        // 暂由调用方按语言键给出，身份统一后改由 integerRadios 直接取。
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
        string Label(string fieldId)=>fields.TryGetValue(fieldId,out var field)&&!string.IsNullOrWhiteSpace(field.DisplayName)
            ?field.DisplayName
            :fieldId;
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

        return new RoiGroupComposerSpec
        {
            ModeFieldId=inheritance.ModeFieldId,
            LocalModeValue=inheritance.LocalMode,
            InheritedModes=new[]
            {
                inheritance.Rectangle.ModeValue,inheritance.Rectangle.ParametersModeValue,
                inheritance.Annulus.ModeValue,inheritance.Annulus.ParametersModeValue
            },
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
            AttachAnchorFieldId=anchorFieldId,
            AttachSection=section
        };
    }
}
