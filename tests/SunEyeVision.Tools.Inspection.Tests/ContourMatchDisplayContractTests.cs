using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Tool.ContourMatch.Runtime;
using Xunit;

namespace SunEyeVision.Tools.Inspection.Tests;

/// <summary>结果显示需求必须完整：缺少 region/outline/point 等声明时结果页会缺图。</summary>
public sealed class ContourMatchDisplayContractTests
{
    /// <summary>
    /// 原件结果显示项的显示名（ui-preview.json 的 ImageViewConfig）。
    /// 原厂 result-tab.png 图像显示项：检测区域(ROI)/匹配结果/匹配点/匹配轮廓点；另本方保留的文本显示。
    /// </summary>
    private static readonly string[] OriginalDisplayItems =
    {
        "检测区域", "匹配结果", "匹配点", "匹配轮廓点", "文本", "盲区"
    };

    [Fact]
    public void Descriptor_declares_rows_identity_rectangle_region_score_outline_and_centroid()
    {
        var tool = new ContourMatchTool();
        var descriptor = tool.ResultDisplay;
        Assert.Equal(ContourMatchSchema.Rows, descriptor.Rows.PortId);
        Assert.Equal(new[] { "element-id" }, descriptor.Identity.MemberFieldPath);
        Assert.Equal(new[] { "box" }, descriptor.Rectangle.MemberFieldPath);
        Assert.Equal(new[] { "region" }, descriptor.GeometrySource.MemberFieldPath);
        Assert.Equal(new[] { "score" }, descriptor.TextValue.MemberFieldPath);
        Assert.Equal(new[] { "judgment-passed" }, descriptor.Passed.MemberFieldPath);
        // 轮廓点是系统类型：工具只声明出口端口，不再在显示合同里声明通道。
        var outline = Assert.IsAssignableFrom<IToolResultOutlineDeclaration>(tool);
        Assert.Equal(ContourMatchSchema.OutlinePoints, outline.OutlinePortId);
        Assert.NotNull(descriptor.Centroid);
        Assert.Equal(new[] { "match-point" }, descriptor.Centroid!.MemberFieldPath);
        Assert.NotNull(descriptor.SelectedRectangleColor);
        descriptor.Validate(tool.ResultSchema);
    }

    [Fact]
    public void Outline_points_are_requested_from_the_host_so_geometry_is_published()
    {
        // 系统按 IToolResultOutlineDeclaration.OutlinePortId 统一请求轮廓点输出。
        var outline = Assert.IsAssignableFrom<IToolResultOutlineDeclaration>(new ContourMatchTool());
        Assert.Equal(ContourMatchSchema.OutlinePoints, outline.OutlinePortId);
    }

    [Fact]
    public void All_original_display_items_exist()
    {
        var tool = new ContourMatchTool();
        var labels = tool.DisplaySettingsSchema.Presentation!.Fields.Select(field => field.DisplayName).ToHashSet(StringComparer.Ordinal);
        foreach (var item in OriginalDisplayItems) Assert.Contains(item, labels);
        var groups = tool.DisplaySettingsSchema.Presentation!.Fields.Select(field => field.Group).Distinct(StringComparer.Ordinal).ToArray();
        Assert.Contains("图像显示", groups);
        Assert.Contains("文本显示", groups);
    }

    [Fact]
    public void Every_graphic_group_declares_visibility_primary_and_style_roles()
    {
        var tool = new ContourMatchTool();
        var fields = tool.DisplaySettingsSchema.Presentation!.Fields;
        var groups = fields.Where(field => field.Layout?.DialogGroup is not null)
            .GroupBy(field => field.Layout!.DialogGroup!, StringComparer.Ordinal).ToArray();
        // 原厂 Display.xml 有 9 个显示对象，其中 InputImage/Data Record/Result List 不是叠加图形；
        // 我方保留 7 个可配组：检测区域 / 匹配结果 / 匹配点 / 匹配轮廓点 / 基准点 / 运行点 / 盲区。
        Assert.Equal(7, groups.Length);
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
        Assert.Contains(text, field => field.FieldId == ContourMatchResultDisplay.Field(ContourMatchResultDisplay.Text, "x")
            && field.Layout!.DecimalPlaces is null);
    }

    [Fact]
    public void Display_settings_are_separate_from_algorithm_settings()
    {
        var tool = new ContourMatchTool();
        var algorithm = tool.SettingsSchema.Inputs.Select(port => port.Id).ToHashSet(StringComparer.Ordinal);
        var display = tool.DisplaySettingsSchema.Inputs.Select(port => port.Id).ToArray();
        Assert.NotEmpty(display);
        Assert.All(display, id => Assert.DoesNotContain(id, algorithm));
        var values = tool.CreateDisplaySettings();
        Assert.Equal(display.Length, values.CopyValues().Count);
        Assert.Equal(ResultDisplayFields.EditorSchema(tool).Inputs.Count, algorithm.Count + display.Length);
    }

    private static Dictionary<string, ParameterSetting> DisplayFields(ContourMatchTool tool)
        => tool.CreateDisplaySettings().CopyValues()
            .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value), StringComparer.Ordinal);

    [Fact]
    public void Appearance_capture_rejects_out_of_range_values()
    {
        var tool = new ContourMatchTool();
        var schema = tool.DisplaySettingsSchema;
        var values = DisplayFields(tool);
        values[ContourMatchResultDisplay.Field(ContourMatchResultDisplay.Match, "opacity")] = new ConstantSetting(2d);
        Assert.ThrowsAny<ArgumentException>(() => tool.CaptureResultDisplay(new FieldSettings(schema.Inputs, values)));
    }

    [Fact]
    public void Default_appearance_is_fully_captured()
    {
        var tool = new ContourMatchTool();
        var appearance = tool.CaptureResultDisplay(new FieldSettings(tool.DisplaySettingsSchema.Inputs, DisplayFields(tool)));
        Assert.True(appearance.Graphic.Visible);
        Assert.True(appearance.Text.Visible);
        Assert.NotNull(appearance.Inspection);
        Assert.NotNull(appearance.Mask);
        Assert.NotNull(appearance.Outline);
        Assert.NotNull(appearance.ReferencePoint);
        Assert.NotNull(appearance.RunPoint);
        Assert.NotNull(appearance.Centroids);
    }

    [Fact]
    public void Text_content_placeholders_resolve_known_tokens_and_reject_unknown_ones()
    {
        var parsed = ContourMatchResultDisplay.ParseContent("匹配分数:{分数}");
        Assert.Single(parsed.Slots);
        Assert.Equal(new[] { "score" }, parsed.Slots[0].Self!.MemberFieldPath);
        Assert.ThrowsAny<ArgumentException>(() => ContourMatchResultDisplay.ParseContent("未知:{不存在}"));
    }

    [Fact]
    public void Result_projection_declares_row_cells_with_region_geometry_source()
    {
        var tool = new ContourMatchTool();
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
        var record = Assert.Single(new ContourMatchTool().ResultSchema.ResultRecords);
        Assert.Equal("ModuleStatus:{0}MatchNum:{1} ", record.Content);
        Assert.Equal(new[] { ContourMatchSchema.Status, ContourMatchSchema.Count }, record.Mapping);
    }

    [Fact]
    public void Result_columns_follow_the_original_colume_order_including_array_channels()
    {
        // 原厂 Colume 顺序：MatchBoxCenterX,MatchBoxCenterY,MatchPointX,MatchPointY,MatchBoxAngle,
        // MatchScale,MatchScaleX,MatchScaleY,MatchScore,MatchModelName。
        // 后三项是顶层数组结果项（IMVSContourMatchModu.xml:92,113,114 的 IsArray="true"），
        // 按 ArrayMatch 逐行取第 i 项，因此列的取值路径必须指向数组端口本身（成员路径为空）。
        var tool = new ContourMatchTool();
        var projection = tool.ResultProjection;
        Assert.Equal(new[] { "box-center-x", "box-center-y", "center-x", "center-y", "box-angle",
            "scale", ContourMatchSchema.ScaleX, ContourMatchSchema.ScaleY, "score", ContourMatchSchema.ModelName },
            projection.Columns.Select(column => column.Key));
        foreach (var key in new[] { ContourMatchSchema.ScaleX, ContourMatchSchema.ScaleY, ContourMatchSchema.ModelName })
        {
            var column = projection.Columns.Single(item => item.Key == key);
            Assert.Equal(key, column.Value!.PortId);
            Assert.Empty(column.Value.MemberFieldPath);
            Assert.Equal(ValueShape.Sequence,
                tool.ResultSchema.Outputs.Single(port => port.Id == key).Type.Shape);
        }
        Assert.Equal(new[] { "尺度X", "尺度Y", "匹配模板名称" },
            new[] { ContourMatchSchema.ScaleX, ContourMatchSchema.ScaleY, ContourMatchSchema.ModelName }
                .Select(key => projection.Columns.Single(column => column.Key == key).DisplayName));
    }

    /// <summary>
    /// 原厂 IMVSContourMatchModu.xml:152-159 的 <c>Combination Name="OutputMask" Style="IMAGE"</c>
    /// → 语言包 zh-cn.xaml:1971「输出掩膜图像」；掩膜按 DisplayImageListDecorator.cs:269 排末尾。
    /// </summary>
    [Fact]
    public void Result_declares_the_original_output_mask_image_object()
    {
        var schema = new ContourMatchTool().ResultSchema;
        var image = Assert.Single(schema.ImageObjects);
        Assert.Equal(ContourMatchSchema.Mask, image.PortId);
        Assert.Equal("输出掩膜图像", image.ObjectName);
        Assert.True(image.IsMask);
        Assert.Contains(schema.Outputs, port => port.Id == image.PortId);
    }
}
