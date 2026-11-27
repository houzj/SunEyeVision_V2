using SunEyeVision.Tool.BlobAnalysis.Runtime;
using Xunit;

namespace SunEyeVision.Tool.BlobAnalysis.Tests;

/// <summary>结果页装配的语义基线：图形组、可见性项与文本项的声明内容。</summary>
public sealed class BlobDisplayAssemblyTests
{
    [Fact]
    public void Graphic_groups_keep_the_original_order_and_count()
    {
        // 原件 IMVSBlobFindModuDisplay.xml 的叠加图形共 9 个，其中 Contour Point 是
        // outlinepoint（带 okcolor/ngcolor/opacity/linewidth），属图形组而非纯可见性项。
        Assert.Equal(8, BlobDisplayDeclaration.GraphicGroups.Count);
        Assert.Equal(new[]
        {
            BlobResultDisplay.Graphic,
            BlobResultDisplay.InnerRectangle,
            BlobResultDisplay.Inspection,
            BlobResultDisplay.ReferencePoint,
            BlobResultDisplay.RunPoint,
            BlobResultDisplay.Mask,
            BlobResultDisplay.Annulus,
            BlobResultDisplay.Outline
        }, BlobDisplayDeclaration.GraphicGroups);
    }

    [Fact]
    public void Every_graphic_group_resolves_all_five_roles()
    {
        Assert.Equal(new[] { "visible", "ok", "ng", "opacity", "width" }, BlobDisplayDeclaration.GraphicRoles);
        foreach (var group in BlobDisplayDeclaration.GraphicGroups)
        foreach (var role in BlobDisplayDeclaration.GraphicRoles)
        {
            var id = BlobDisplayDeclaration.FieldId(group, role);
            Assert.StartsWith(group + ".", id);
            Assert.EndsWith("." + role, id);
        }
    }

    [Fact]
    public void Visibility_items_cover_text_and_outline_only()
    {
        // 轮廓点已改为图形组（见 Graphic_groups_keep_the_original_order_and_count），
        // 纯可见性项只剩文本组总开关。
        Assert.Equal(new[] { BlobResultDisplay.Text }, BlobDisplayDeclaration.VisibilityGroups);
        Assert.Equal(1, BlobDisplayDeclaration.VisibilityGroups.Count);
    }

    [Fact]
    public void Text_display_resolves_the_seven_declared_roles()
    {
        Assert.Equal(new[] { "content", "ok", "ng", "size", "opacity", "x", "y" }, BlobDisplayDeclaration.TextRoles);
        foreach (var role in BlobDisplayDeclaration.TextRoles)
            Assert.Equal(BlobResultDisplay.Text + "." + role,
                BlobDisplayDeclaration.FieldId(BlobDisplayDeclaration.TextGroup, role));
    }

    /// <summary>
    /// 结果区图像下拉按原厂 Display.xml 的图像对象取名，掩膜对象排到末尾
    /// （DisplayImageListDecorator.cs:268,273）。
    /// </summary>
    [Fact]
    public void Image_objects_follow_the_original_display_object_names_and_mark_the_mask()
    {
        var objects = new BlobTool().ResultSchema.ImageObjects;
        Assert.Equal(new[]
        {
            (BlobSchema.Field(5), "显示Blob图像", false),
            (BlobSchema.Field(6), "显示二值化图像", false),
            (BlobSchema.MaskImagePort, "输出掩膜", true)
        }, objects.Select(item => (item.PortId, item.ObjectName, item.IsMask)));
        Assert.True(objects[^1].IsMask);
    }

    /// <summary>原厂 datarecord 的标量汇总行与逐 Blob 行。</summary>
    [Fact]
    public void History_record_matches_the_original_datarecord_template()
    {
        var schema = new BlobTool().ResultSchema;
        var record = Assert.Single(schema.ResultRecords);
        Assert.Equal("Module Status:{0}Blob Numer{1}Total Area{2}", record.Content);
        Assert.Equal(new[] { BlobSchema.ModuleStatusPort, BlobSchema.Field(11), BlobSchema.Field(12) },
            record.Mapping);
        // 原厂第二条（ArrayMatch）：每个 Blob 一行。
        var perInstance = Assert.Single(schema.RowRecords);
        Assert.Equal("BlobInfo{ID}:Area{0},Circumference{1},CentroidX{2},CentroidY{3},Angle{4}",
            perInstance.Content);
        Assert.Equal(new[] { "area", "perimeter", "centroid-x", "centroid-y", "oriented-bounds/angle-degrees" },
            perInstance.Members);
    }
}
