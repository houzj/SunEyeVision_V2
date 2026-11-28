using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;
using Xunit;

namespace SunEyeVision.UI.Tests.ParameterDeclarations;

/// <summary>
/// 平台按工具声明生成 ROI 组规格：模式、来源、参数行、区域类型与掩膜字段都从声明推出，
/// 工具不再手写规格。
/// </summary>
public sealed class RoiGroupComposerSpecFactoryTests
{
    private static RoiEditDeclaration Declaration() => new(
        "roi.document", "image",
        new[]
        {
            new RoiEditGroupDeclaration("inspection", "形状", false, 16, "full"),
            new RoiEditGroupDeclaration("mask", "屏蔽区", true, 8, "none")
        },
        Inheritance: new RoiInheritanceSpec(
            "roi.mode", "Local",
            new RoiFamilySpec("Rectangle", "RectangleParameters", "roi.rect.source",
                new[] { "center-x", "center-y", "width", "height" }, "rect"),
            new RoiFamilySpec("Annulus", "AnnulusParameters", "roi.annulus.source",
                new[] { "annulus-center-x", "annulus-center-y", "inner", "outer" }, "annulus"),
            64),
        MaskInheritance: new RoiMaskInheritanceDeclaration("roi.mask.mode", "roi.mask.source", 64),
        ItemNames: new[] { "检测区域", "屏蔽区域" },
        AreaTypeFieldId: "roi.area-type",
        MaskImageFieldId: "roi.mask-image",
        OutputMaskFieldId: "roi.output-mask");

    private static ToolSchema Schema(params string[] fieldIds)
    {
        var ports = fieldIds.Select(id => new Port(id, TypeRef.ScalarOf(ScalarKind.Int64), false)).ToArray();
        var fields = fieldIds.Select((id, index) =>
            new FieldPresentation(id, "字段 " + id, "ROI区域", index, FieldEditorKind.Scalar)).ToArray();
        return new ToolSchema(ports, Array.Empty<Port>(), new ToolPresentation(fields));
    }

    [Fact]
    public void Declaration_drives_the_roi_group_spec()
    {
        var spec = RoiGroupComposerSpecFactory.From(Declaration(), Schema("roi.area-type", "roi.mask-image", "roi.output-mask"),
            "image", "ROI区域");

        Assert.Equal("roi.mode", spec.ModeFieldId);
        Assert.Equal("Local", spec.LocalModeValue);
        Assert.Equal(new[] { "Rectangle", "RectangleParameters", "Annulus", "AnnulusParameters" }, spec.InheritedModes);
        Assert.Equal("roi.rect.source", spec.RectangleSourceFieldId);
        Assert.Equal("roi.annulus.source", spec.AnnulusSourceFieldId);
        Assert.Equal(4, spec.RectangleParameterRows.Count);
        Assert.Equal(4, spec.AnnulusParameterRows.Count);
        Assert.All(spec.RectangleParameterRows, row => Assert.False(string.IsNullOrWhiteSpace(row.Label)));
        Assert.Equal("roi.area-type", spec.AreaTypeFieldId);
        Assert.Equal("字段 roi.area-type", spec.AreaTypeLabel);
        Assert.Equal("roi.mask-image", spec.MaskImageFieldId);
        Assert.Equal("roi.output-mask", spec.OutputMaskFieldId);
        Assert.Equal("roi.mask.mode", spec.MaskInheritedFieldId);
        Assert.Equal("roi.mask.source", spec.MaskSourceFieldId);
        Assert.Equal("image", spec.AttachAnchorFieldId);
        Assert.Equal("ROI区域", spec.AttachSection);
    }

    [Fact]
    public void Missing_optional_page_fields_leave_the_rows_absent_instead_of_guessing()
    {
        var declaration = new RoiEditDeclaration("roi.document", "image",
            new[] { new RoiEditGroupDeclaration("inspection", "形状", false, 16, "full") },
            Inheritance: new RoiInheritanceSpec("roi.mode", "Local",
                new RoiFamilySpec("Rectangle", "RectangleParameters", "roi.rect.source", new[] { "center-x" }, "rect"),
                new RoiFamilySpec("Annulus", "AnnulusParameters", "roi.annulus.source", new[] { "inner" }, "annulus"),
                16));

        var spec = RoiGroupComposerSpecFactory.From(declaration, Schema("roi.area-type"), "image", "ROI区域");

        Assert.Null(spec.AreaTypeFieldId);
        Assert.Null(spec.AreaTypeLabel);
        Assert.Null(spec.MaskImageFieldId);
        Assert.Null(spec.OutputMaskFieldId);
        Assert.Null(spec.MaskSourceFieldId);
    }

    [Fact]
    public void Declaration_without_inheritance_is_rejected()
    {
        var declaration = new RoiEditDeclaration("roi.document", "image",
            new[] { new RoiEditGroupDeclaration("inspection", "形状", false, 16, "full") });

        Assert.Throws<InvalidOperationException>(() =>
            RoiGroupComposerSpecFactory.From(declaration, Schema(), "image", "ROI区域"));
    }
}
