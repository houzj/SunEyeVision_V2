using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Tool.GrayMatch.Runtime;
using Xunit;

namespace SunEyeVision.Tools.Inspection.Tests;

/// <summary>结果显示需求必须完整：缺少 region/point 等声明时结果页会缺图。</summary>
public sealed class GrayMatchDisplayContractTests
{
    /// <summary>原件结果显示项的显示名（ui-preview.json 的 ImageViewConfig：CheckZone→检测区域）。</summary>
    private static readonly string[] OriginalDisplayItems =
    {
        "检测区域", "匹配结果", "匹配位置", "基准点", "运行点", "文本"
    };

    [Fact]
    public void Descriptor_declares_rows_identity_rectangle_region_score_and_centroid()
    {
        var tool = new GrayMatchTool();
        var descriptor = tool.ResultDisplay;
        Assert.Equal(GrayMatchSchema.Rows, descriptor.Rows.PortId);
        Assert.Equal(new[] { "element-id" }, descriptor.Identity.MemberFieldPath);
        Assert.Equal(new[] { "box" }, descriptor.Rectangle.MemberFieldPath);
        Assert.Equal(new[] { "region" }, descriptor.GeometrySource.MemberFieldPath);
        Assert.Equal(new[] { "score" }, descriptor.TextValue.MemberFieldPath);
        Assert.Equal(new[] { "judgment-passed" }, descriptor.Passed.MemberFieldPath);
        // 灰度匹配没有轮廓点输出：不实现系统轮廓点契约。
        Assert.False(tool is IToolResultOutlineOutput);
        Assert.NotNull(descriptor.Centroid);
        Assert.Equal(new[] { "match-point" }, descriptor.Centroid!.MemberFieldPath);
        Assert.NotNull(descriptor.SelectedRectangleColor);
        descriptor.Validate(tool.ResultSchema);
    }

    [Fact]
    public void All_original_display_items_exist()
    {
        var tool = new GrayMatchTool();
        var labels = tool.DisplaySettingsSchema.Presentation!.Fields.Select(field => field.DisplayName).ToHashSet(StringComparer.Ordinal);
        foreach (var item in OriginalDisplayItems) Assert.Contains(item, labels);
        var groups = tool.DisplaySettingsSchema.Presentation!.Fields.Select(field => field.Group).Distinct(StringComparer.Ordinal).ToArray();
        Assert.Contains("图像显示", groups);
        Assert.Contains("文本显示", groups);
    }

    [Fact]
    public void Every_graphic_group_declares_visibility_primary_and_style_roles()
    {
        var tool = new GrayMatchTool();
        var fields = tool.DisplaySettingsSchema.Presentation!.Fields;
        var groups = fields.Where(field => field.Layout?.DialogGroup is not null)
            .GroupBy(field => field.Layout!.DialogGroup!, StringComparer.Ordinal).ToArray();
        Assert.Equal(5, groups.Length);
        foreach (var group in groups)
        {
            var members = group.ToArray();
            Assert.Equal(5, members.Length);
            var primary = Assert.Single(members.Where(field => field.Layout!.DialogPrimary));
            Assert.Equal(group.Key + ".visible", primary.FieldId.ToString());
            Assert.False(string.IsNullOrWhiteSpace(members[0].Layout!.DialogTitle));
            Assert.All(members, member => Assert.Equal(members[0].Layout!.Page, member.Layout!.Page));
        }
        var text = fields.Where(field => field.Group == "文本显示").ToArray();
        Assert.Equal(7, text.Length);
        Assert.All(text, field => Assert.Null(field.Layout!.DialogGroup));
        Assert.Contains(text, field => field.FieldId == GrayMatchResultDisplay.Field(GrayMatchResultDisplay.Text, "x")
            && field.Layout!.DecimalPlaces is null);
    }

    [Fact]
    public void Display_settings_are_separate_from_algorithm_settings()
    {
        var tool = new GrayMatchTool();
        var algorithm = tool.SettingsSchema.Inputs.Select(port => port.Id).ToHashSet(StringComparer.Ordinal);
        var display = tool.DisplaySettingsSchema.Inputs.Select(port => port.Id).ToArray();
        Assert.NotEmpty(display);
        Assert.All(display, id => Assert.DoesNotContain(id, algorithm));
        var values = tool.CreateDisplaySettings();
        Assert.Equal(display.Length, values.CopyValues().Count);
        Assert.Equal(ResultDisplayFields.EditorSchema(tool).Inputs.Count, algorithm.Count + display.Length);
    }

    private static Dictionary<string, ParameterSetting> DisplayFields(GrayMatchTool tool)
        => tool.CreateDisplaySettings().CopyValues()
            .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value), StringComparer.Ordinal);

    [Fact]
    public void Appearance_capture_rejects_out_of_range_values()
    {
        var tool = new GrayMatchTool();
        var schema = tool.DisplaySettingsSchema;
        var values = DisplayFields(tool);
        values[GrayMatchResultDisplay.Field(GrayMatchResultDisplay.Match, "opacity")] = new ConstantSetting(2d);
        Assert.ThrowsAny<ArgumentException>(() => tool.CaptureResultDisplay(new FieldSettings(schema.Inputs, values)));
    }

    [Fact]
    public void Default_appearance_is_fully_captured()
    {
        var tool = new GrayMatchTool();
        var appearance = tool.CaptureResultDisplay(new FieldSettings(tool.DisplaySettingsSchema.Inputs, DisplayFields(tool)));
        Assert.True(appearance.Graphic.Visible);
        Assert.True(appearance.Text.Visible);
        Assert.NotNull(appearance.Inspection);
        Assert.Null(appearance.Mask);
        Assert.Null(appearance.Outline);
        Assert.NotNull(appearance.ReferencePoint);
        Assert.NotNull(appearance.RunPoint);
        Assert.NotNull(appearance.Centroids);
    }

    [Fact]
    public void Text_content_placeholders_resolve_known_tokens_and_reject_unknown_ones()
    {
        var parsed = GrayMatchResultDisplay.ParseContent("匹配分数:{分数}");
        Assert.Single(parsed.Slots);
        Assert.Equal(new[] { "score" }, parsed.Slots[0].Self!.MemberFieldPath);
        Assert.ThrowsAny<ArgumentException>(() => GrayMatchResultDisplay.ParseContent("未知:{不存在}"));
    }

    [Fact]
    public void Result_projection_declares_row_cells_with_region_geometry_source()
    {
        var tool = new GrayMatchTool();
        var projection = tool.ResultProjection;
        Assert.Equal(ResultProjectionKind.StandardTable, projection.Kind);
        Assert.Equal(ResultCardinality.Many, projection.Cardinality);
        Assert.Equal("element-id", projection.ElementIdentityFieldId);
        Assert.Empty(projection.Validate(tool.ResultSchema));
        var score = projection.Columns.Single(column => column.Key == "score");
        Assert.Equal(new[] { "score" }, score.Value!.MemberFieldPath);
        Assert.Equal(new[] { "region" }, score.GeometrySource!.MemberFieldPath);
        Assert.Equal(new[] { "match-point" }, score.Geometry!.MemberFieldPath);
    }

    [Fact]
    public void History_record_matches_the_original_datarecord_template()
    {
        // 原厂 datarecord：Content="ModuleStatus:{0}MatchNum:{1} " Mapping="ModuStatus,MatchNum"。
        var schema = new GrayMatchTool().ResultSchema;
        var record = Assert.Single(schema.ResultRecords);
        Assert.Equal("ModuleStatus:{0}MatchNum:{1} ", record.Content);
        Assert.Equal(new[] { GrayMatchSchema.Status, GrayMatchSchema.Count }, record.Mapping);
        // 原厂第二条（ArrayMatch）：每个匹配目标一行。
        var perInstance = Assert.Single(schema.RowRecords);
        Assert.Equal("MatchResult{ID}:CenterPoint({0},{1}) MatchPoint({2},{3}) Angle = {4} Score = {5}",
            perInstance.Content);
        Assert.Equal(new[] { "box/center/x", "box/center/y", "center-x", "center-y", "box/angle-degrees", "score" },
            perInstance.Members);
    }

    /// <summary>
    /// 原厂 Display.xml 的图像对象 <c>Object Name="OutputMask"</c>（语言包 zh-cn.xaml:1971
    /// 「输出掩膜图像」）决定结果区图像下拉的条目名；掩膜按 DisplayImageListDecorator.cs:269 排末尾。
    /// </summary>
    [Fact]
    public void Result_declares_the_original_output_mask_image_object()
    {
        var schema = new GrayMatchTool().ResultSchema;
        var image = Assert.Single(schema.ImageObjects);
        Assert.Equal(GrayMatchSchema.Mask, image.PortId);
        Assert.Equal("输出掩膜图像", image.ObjectName);
        Assert.True(image.IsMask);
        Assert.Contains(schema.Outputs, port => port.Id == image.PortId);
    }
}
