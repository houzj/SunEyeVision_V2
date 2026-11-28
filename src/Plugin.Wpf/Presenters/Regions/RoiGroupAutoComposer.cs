using System;
using System.Collections.Generic;
using System.Windows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;

namespace SunEyeVision.Plugin.Wpf.Presenters.Regions;

/// <summary>
/// 按工具声明把 ROI 组装配进参数页：抑制重复行、生成规格、按锚点方向归位。
/// 原厂把「ROISelecter 数据 + 平台控件 + 模板归位」都在平台完成，工具只给声明；
/// 本类是这一分工在参数页侧的落点，工具不再写挂接回调。
/// </summary>
public static class RoiGroupAutoComposer
{
    public static NativeRoiUiDraftControls Compose(
        DeclaredFieldsView fields,
        DeclaredInputFieldsView inputs,
        RoiEditDeclaration declaration,
        ToolSchema schema,
        string section,
        IReadOnlyList<NativeIntegerRadioChoice>? areaTypeChoices = null,
        string? areaTypeLabel = null,
        IReadOnlyDictionary<string, NativeIntegerRadioOptions>? integerRadios = null,
        Action<NativeRoiUiDraftControls>? observe = null)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(section);

        if (declaration.SuppressedFieldIds.Count != 0) fields.SuppressFieldRows(declaration.SuppressedFieldIds);
        var anchor = declaration.AttachAnchorFieldId
            ?? throw new InvalidOperationException("ROI 声明没有挂接锚点字段，参数页不能按声明归位。");
        var label = areaTypeLabel
            ?? (declaration.AreaTypeLabelKey is { Length: >0 } key
                ? SunEyeVision.Plugin.Wpf.Native.Common.Localization.AppLocalizationService.GetLang(key)
                : null);
        var spec = RoiGroupComposerSpecFactory.From(declaration, schema, anchor, section,
            integerRadios: integerRadios, areaTypeChoices: areaTypeChoices, areaTypeLabel: label);
        return NativeRoiGroupComposer.Compose(inputs, spec, (_, content, group) =>
        {
            if (content is NativeRoiUiDraftControls controls)
                fields.AddAfterField(anchor, controls, followAnchorVisibility: false, insertBefore: declaration.AttachBefore);
            else
                fields.AddToGroup(group ?? section, content);
        }, observe);
    }
}
