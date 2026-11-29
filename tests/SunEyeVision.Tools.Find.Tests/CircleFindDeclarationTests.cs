using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Wpf.Adapters.Regions;
using SunEyeVision.Plugin.Wpf.Regions;
using SunEyeVision.Tool.CircleFind.Runtime;
using SunEyeVision.Tool.LineFind.Runtime;
using Xunit;

namespace SunEyeVision.Tools.Find.Tests;

/// <summary>
/// 圆查找契约面：六必需契约 + 呈现契约 + 运行时预热；字段默认值逐项锚定原厂 parameters.json，
/// 范围/枚举锚定托管 CircleFindParam.cs。算法数值待补证，本测试不验证数值输出。
/// </summary>
public sealed class CircleFindDeclarationTests
{
    [Fact]
    public void Runtime_declares_stable_identity_catalog_and_required_contracts()
    {
        var tool = new CircleFindTool();
        Assert.Equal("CircleFind", tool.ToolId);
        Assert.Equal("圆查找", tool.Catalog.DisplayName);
        Assert.Equal("定位", tool.Catalog.Category);
        Assert.False(string.IsNullOrWhiteSpace(tool.Catalog.Description));
        Assert.Equal("circle-find", tool.Catalog.IconKey);
        Assert.IsAssignableFrom<IToolSettingsFields>(tool);
        Assert.IsAssignableFrom<IToolCatalogProvider>(tool);
        Assert.IsAssignableFrom<IToolResultPresentationProvider>(tool);
        Assert.IsAssignableFrom<IToolResultDisplayProvider>(tool);
        Assert.IsAssignableFrom<IToolRuntimeInitialization>(tool);
    }

    [Fact]
    public void Describe_declares_image_roi_fixture_inputs_and_output_ports()
    {
        var schema = new CircleFindTool().Describe();
        var byId = schema.Inputs.ToDictionary(port => port.Id);
        Assert.True(byId.ContainsKey(CircleFindSchema.ImageInput));
        Assert.Equal(TypeRef.ResourceOf(ResourceKind.Image), byId[CircleFindSchema.ImageInput].Type);
        Assert.True(byId[CircleFindSchema.ImageInput].Required);
        Assert.Equal(FieldEditModes.Reference, byId[CircleFindSchema.ImageInput].EditModes);
        Assert.False(byId[CircleFindSchema.RoiInput].Required);
        Assert.True(byId[CircleFindSchema.FixtureInput].Nullable);
        Assert.Equal(CircleFindSchema.ImageInput, schema.WorkflowImageInputId);
        Assert.Equal(CircleFindSchema.Outputs, new CircleFindTool().ResultSchema.Outputs);
    }

    [Fact]
    public void Settings_defaults_match_original_parameters_json()
    {
        var s = new CircleFindSettings();
        Assert.Equal(0, s.RoiType);
        Assert.False(s.PositionCorrectionEnabled);
        Assert.Equal(10, s.RadiusRangeMin);
        Assert.Equal(100, s.RadiusRangeMax);
        Assert.Equal(1, s.FindMode);
        Assert.Equal(3, s.EdgePolarity);
        Assert.Equal(15, s.EdgeThresh);
        Assert.Equal(2, s.EdgeWidth);
        Assert.Equal(30, s.RadNum);
        Assert.Equal(0, s.RejectNum);
        Assert.False(s.CoarseDetectFlag);
        Assert.Equal(8, s.CcdSampleScale);
        Assert.Equal(10, s.CcdCircleThresh);
        Assert.Equal(5, s.RejectDist);
        Assert.Equal(5, s.ProLength);
        Assert.Equal(2, s.InitType);
        Assert.Equal(2, s.FitFun);
        Assert.False(s.RadiusLimitEnable);
        Assert.Equal(99999d, s.RadiusLimitHigh);
        Assert.Equal(99999d, s.CenterXLimitHigh);
        Assert.Equal(99999d, s.CenterYLimitHigh);
        Assert.Equal(100d, s.FitErrorLimitHigh);
        Assert.Equal(3, s.FitPointsLimitLow);
        Assert.Equal(200, s.FitPointsLimitHigh);
    }

    [Fact]
    public void Default_settings_pass_admission_and_out_of_range_is_rejected()
    {
        var tool = new CircleFindTool();
        Assert.Empty(tool.Validate(new CircleFindSettings()));
        var invalid = new CircleFindSettings { EdgeThresh = 256 };
        Assert.NotEmpty(tool.Validate(invalid));
        var invalidEnum = new CircleFindSettings { FindMode = 0 };
        Assert.NotEmpty(tool.Validate(invalidEnum));
        var invalidPair = new CircleFindSettings { RadiusLimitEnable = true, RadiusLimitLow = 100, RadiusLimitHigh = 10 };
        Assert.NotEmpty(tool.Validate(invalidPair));
    }

    [Fact]
    public void Settings_roundtrip_through_declared_fields()
    {
        var tool = new CircleFindTool();
        var source = new CircleFindSettings { FindMode = 2, EdgeThresh = 80, RadNum = 45, FitFun = 3,
            CenterXLimitEnable = true, CenterXLimitLow = -10, CenterXLimitHigh = 20 };
        var values = tool.ReadSettings(source);
        var restored = Assert.IsType<CircleFindSettings>(tool.MaterializeSettings(values));
        Assert.Equal(source.FindMode, restored.FindMode);
        Assert.Equal(source.EdgeThresh, restored.EdgeThresh);
        Assert.Equal(source.RadNum, restored.RadNum);
        Assert.Equal(source.FitFun, restored.FitFun);
        Assert.Equal(source.CenterXLimitEnable, restored.CenterXLimitEnable);
        Assert.Equal(source.CenterXLimitLow, restored.CenterXLimitLow);
    }

    [Fact]
    public void Result_projection_and_display_declarations_are_valid()
    {
        var tool = new CircleFindTool();
        Assert.Empty(tool.ResultProjection.Validate(tool.ResultSchema));
        tool.ResultDisplay.Validate(tool.ResultSchema); // 无效声明会在此抛出异常
        Assert.Equal(ResultProjectionKind.StandardTable, tool.ResultProjection.Kind);
        // 原厂结果表列 CenterX,CenterY,Radius,FitError（取证文档 13.12）；「序号」由结果表自身生成。
        Assert.Equal(4, tool.ResultProjection.Columns.Count);
    }


    [Fact]
    public void Display_page_declares_the_eleven_original_rows()
    {
        var rows = CircleFindResultDisplay.Schema.Presentation!.Fields
            .Where(field => field.FieldId.EndsWith(".visible", StringComparison.Ordinal))
            .OrderBy(field => field.Order)
            .Select(field => field.DisplayName)
            .ToArray();
        Assert.Equal(new[]
        {
            "圆结果", "圆心点", "轮廓点", "检测区域", "卡尺框", "卡尺框检测区",
            "基准点", "运行点", "文本", "屏蔽区多边形", "扇环检测区域"
        }, rows);
        // 显示行样式来自 Display.xml:60/76：卡尺框/卡尺框检测区 #0000ff；
        // 粗细按原厂界面读数 1.00（13.14 用户裁决，XML 的 linewidth=2 仅留档）。
        var defaults = CircleFindResultDisplay.Defaults()
            .Get<RecordValue>(CircleFindResultDisplay.Field(CircleFindResultDisplay.CaliperBox, "ok"));
        Assert.Equal(0L, defaults.Get<long>("r"));
        Assert.Equal(0L, defaults.Get<long>("g"));
        Assert.Equal(255L, defaults.Get<long>("b"));
        Assert.Equal(1d, CircleFindResultDisplay.Defaults()
            .Get<double>(CircleFindResultDisplay.Field(CircleFindResultDisplay.CaliperBox, "width")));
    }

    [Fact]
    public void Outputs_declare_the_original_caliper_roi_annulus_and_blind_polygon_members()
    {
        var outputs = new CircleFindTool().ResultSchema.Outputs.ToDictionary(port => port.Id);
        Assert.True(outputs.ContainsKey(CircleFindSchema.CaliperBoxOutput));
        Assert.True(outputs.ContainsKey(CircleFindSchema.DetectCaliperBoxOutput));
        Assert.True(outputs.ContainsKey(CircleFindSchema.RoiOutput));
        Assert.True(outputs.ContainsKey(CircleFindSchema.AnnulusOutput));
        Assert.True(outputs.ContainsKey(CircleFindSchema.BlindPointNum));
        Assert.True(outputs.ContainsKey(CircleFindSchema.BlindPoints));
        Assert.True(outputs.ContainsKey(CircleFindSchema.BlindStrings));
        Assert.Equal(ValueShape.Sequence, outputs[CircleFindSchema.CaliperBoxOutput].Type.Shape);
    }


    [Fact]
    public void Graphic_shape_follows_the_original_object_type()
    {
        // 原厂 IMVSCircleFindModuDisplay.xml:18「Circle Result」Type="circle"：主图形按圆绘制。
        var descriptor = CircleFindResultDisplay.Descriptor;
        Assert.Equal("circle", Assert.Single(descriptor.Circle!.MemberFieldPath));
        Assert.Null(descriptor.Line);
        descriptor.Validate(new CircleFindTool().ResultSchema);
        // 把主图形声明成直线必须在声明期报错，不能静默画错形状。
        var wrong = new ResultDisplayDescriptor(descriptor.Rows, descriptor.Identity, descriptor.Rectangle,
            descriptor.GeometrySource, descriptor.TextValue, descriptor.Passed,
            selectedRectangleColor: descriptor.SelectedRectangleColor, centroid: descriptor.Centroid,
            circle: new(CircleFindSchema.Rows, new[] { "rectangle" }));
        Assert.Throws<ArgumentException>(() => wrong.Validate(new CircleFindTool().ResultSchema));
    }

    [Fact]
    public void Display_page_composition_groups_every_graphic_and_keeps_the_text_row()
    {
        var options = SunEyeVision.Tool.CircleFind.Wpf.Views.CircleFindDisplayUi.Configure(new SunEyeVision.Plugin.Wpf.Presenters.Parameters.ToolSettingsViewOptions());
        Assert.Equal(new[]
        {
            CircleFindResultDisplay.Circle, CircleFindResultDisplay.CentrePoint, CircleFindResultDisplay.Outline,
            CircleFindResultDisplay.CheckZone, CircleFindResultDisplay.CaliperBox, CircleFindResultDisplay.DetectCaliperBox,
            CircleFindResultDisplay.ReferencePoint, CircleFindResultDisplay.RunPoint,
            CircleFindResultDisplay.BlindZone, CircleFindResultDisplay.Annulus
        }, options.GraphicDisplays!.Select(option => option.GroupId).ToArray());
        // 文本行的样式七项不进参数页，只保留「文本」眼睛行。
        foreach (var role in new[] { "content", "ok", "ng", "size", "opacity", "x", "y" })
            Assert.Contains(CircleFindResultDisplay.Field(CircleFindResultDisplay.Text, role), options.SuppressedFieldRows!);
        Assert.DoesNotContain(CircleFindResultDisplay.Field(CircleFindResultDisplay.Text, "visible"), options.SuppressedFieldRows!);
    }


    [Fact]
    public void Caliper_count_row_is_declared_as_the_geometry_member_editor()
    {
        var roi = Assert.IsType<RoiEditDeclaration>(new CircleFindTool().RoiEdit);
        // 原厂 RadNum 行带 ROIBindingPath=CaliperNum（Integer_CircleFind.cs:14-27）：只有几何一份真值。
        Assert.Equal(CircleFindFields.RadNum, roi.CaliperCountFieldId);
        var fields = CircleFindFields.Schema.Presentation!.Fields.ToDictionary(field => field.FieldId);
        Assert.Equal(3, fields[CircleFindFields.RadNum].Layout!.Minimum);
        Assert.Equal(1000, fields[CircleFindFields.RadNum].Layout!.Maximum);
    }

    [Fact]
    public void New_caliper_geometry_takes_the_declared_count_and_keeps_it_through_the_document_roundtrip()
    {
        // 绘制种值：参数行 20 → 新画的圆卡尺就是 20 个卡尺框（不再用控件默认 30）。
        var drawn = RoiGeometryEditing.Create("circle-caliper", new Point2(100, 100), new Point2(140, 100), caliperCount: 20);
        Assert.Equal(20, drawn.Get<long>("caliper-num"));

        // 参数行改值 → 几何改值 → 文档记录跟着变（原厂同一份值）。
        var values = RoiGeometryEditing.Values(drawn);
        values["caliper-num"] = 7L;
        var changed = RoiGeometryEditing.Checked(values);
        var document = RoiShapeProjection.FromNative(changed, RoiShapeProjection.FromNative(drawn));
        Assert.Equal("circle-caliper", document.Get<string>("kind"));
        Assert.Equal(7, document.Get<long>("caliper-num"));

        // 未声明数量时仍用几何默认值（圆 30 / 线 6）。
        Assert.Equal(30, RoiGeometryEditing.Create("circle-caliper", new Point2(0, 0), new Point2(10, 0)).Get<long>("caliper-num"));
        Assert.Equal(6, RoiGeometryEditing.Create("line-caliper", new Point2(0, 0), new Point2(10, 0)).Get<long>("caliper-num"));
        Assert.Equal(6, RoiGeometryEditing.Create("sector-caliper", new Point2(0, 0), new Point2(10, 0)).Get<long>("caliper-num"));
        // 显式种值对三种卡尺都生效。
        Assert.Equal(12, RoiGeometryEditing.Create("sector-caliper", new Point2(0, 0), new Point2(10, 0), caliperCount: 12).Get<long>("caliper-num"));
    }

    [Fact]
    public void Display_settings_expose_all_original_image_view_items()
    {
        var tool = new CircleFindTool();
        var defaults = tool.CreateDisplaySettings();
        Assert.NotEmpty(defaults.CopyValues());
        Assert.NotEmpty(tool.DisplaySettingsSchema.Inputs);
        tool.ResultDisplay.Validate(tool.ResultSchema);
    }

    [Fact]
    public void Algorithm_pending_capability_and_session_are_explicit()
    {
        // Session 可创建；能力声明 halcon 供运行时预热（执行链见 CircleFindExecutionTests）。
        var tool = new CircleFindTool();
        Assert.NotNull(tool.CreateSession());
        Assert.Contains("halcon", tool.Capabilities().ResourceKeys);
    }

    [Fact]
    public void Roi_declaration_matches_the_original_caliper_selector_and_four_inheritance_tiers()
    {
        var tool = new CircleFindTool();
        var roi = Assert.IsType<RoiEditDeclaration>(tool.RoiEdit);
        var schema = tool.SettingsSchema;

        // 原厂 IMVSCircleFindModuAlgorithmTab.xml:21 的 ROISelection（整图来自 FullScreenEnable=True，13.2）。
        Assert.Equal(new[] { "Box", "CircleCaliper", "SectorCaliper" }, roi.RoiShapes);
        // 原厂 FullScreenEnable=True：形状行第一枚是「整图」（13.2 实机）。
        Assert.True(roi.FullScreenEnable);
        // 原厂 InheritWayGroup2 四档（Group.xml:1308-1333）：页面档位留空即四档全出。
        Assert.Empty(roi.InheritOptions);
        Assert.NotNull(roi.Inheritance);
        Assert.Equal(new[] { "Rectangle", "RectangleParameters", "Annulus", "AnnulusParameters" },
            roi.Inheritance!.AllModeValues.Skip(1).ToArray());
        Assert.Equal(new[] { "ROI中心点X", "ROI中心点Y", "ROI宽度", "ROI高度", "ROI角度" },
            roi.Inheritance!.Rectangle.RowLabels.ToArray());
        Assert.Equal(new[] { "圆中心X", "圆中心Y", "内径", "外径", "起始角度", "角度范围" },
            roi.Inheritance!.Annulus.RowLabels.ToArray());
        // 原厂 ExternROITypeGroup（屏蔽区）与 AssistGroup（位置修正）。
        Assert.Contains(roi.Groups, group => group.IsMask);
        Assert.NotNull(roi.MaskInheritance);
        Assert.NotNull(roi.Assist);
        Assert.Equal(3, roi.Assist!.ModeChoices.Count);
        // 节点身份必须在设置契约里真实存在，否则参数页无法按声明建 ROI 节点。
        Assert.Contains(schema.Inputs, port => port.Id == CircleFindFields.RoiType);
        Assert.Contains(schema.Inputs, port => port.Id == CircleFindFields.PositionCorrectionEnabled);
        // 文档字段只在执行契约声明一次：设置契约重复声明会让保存报"三份身份必须唯一"。
        Assert.Contains(tool.Describe().Inputs, port => port.Id == roi.DocumentFieldId);
        Assert.DoesNotContain(schema.Inputs, port => port.Id == roi.DocumentFieldId);
        Assert.Contains(schema.Presentation!.Fields,
            field => field.FieldId == CircleFindFields.RoiType
                && field.DisplayType == DeclaredFieldTemplateKey.ROISelecter
                && field.Layout!.Page == "基本参数"
                && field.Layout!.Section == "ROI区域");
    }

    [Fact]
    public void Run_page_is_flat_and_advanced_rows_sit_in_the_bottom_fold()
    {
        var fields = CircleFindFields.Schema.Presentation!.Fields
            .Where(field => field.Layout?.Page == "运行参数")
            .OrderBy(field => field.Order)
            .ToArray();

        Assert.Equal(new[]
        {
            CircleFindFields.RadiusRangeMin, CircleFindFields.RadiusRangeMax,
            CircleFindFields.FindMode, CircleFindFields.EdgePolarity, CircleFindFields.EdgeThresh,
            CircleFindFields.EdgeWidth, CircleFindFields.RadNum, CircleFindFields.RejectNum,
            CircleFindFields.CoarseDetectFlag, CircleFindFields.CcdSampleScale, CircleFindFields.CcdCircleThresh,
            CircleFindFields.RejectDist, CircleFindFields.ProLength, CircleFindFields.InitType, CircleFindFields.FitFun
        }, fields.Select(field => field.FieldId).ToArray());

        // 原厂运行参数页只有一个无标题 Category（13.4 实机）。
        Assert.All(fields.Where(field => field.Layout!.Advanced == false),
            field => Assert.True(field.Layout!.NoHeader));
        // 原厂 Expand 折叠 4 行（13.6 实机）：剔除距离/投影宽度/初始拟合/拟合方式。
        Assert.Equal(new[] { CircleFindFields.RejectDist, CircleFindFields.ProLength, CircleFindFields.InitType, CircleFindFields.FitFun },
            fields.Where(field => field.Layout!.Advanced).Select(field => field.FieldId).ToArray());
        // 13.12：下采样系数与圆定位敏感度只在「初定位」开启时出现。
        foreach (var id in new[] { CircleFindFields.CcdSampleScale, CircleFindFields.CcdCircleThresh })
            Assert.Equal(new FieldCondition(CircleFindFields.CoarseDetectFlag, true),
                fields.Single(field => field.FieldId == id).Layout!.VisibleWhen);
    }

    [Fact]
    public void Original_texts_and_choice_sets_are_used()
    {
        var fields = CircleFindFields.Schema.Presentation!.Fields.ToDictionary(field => field.FieldId);
        string[] Labels(string id) => fields[id].ChoiceLabels!.Values.ToArray();

        Assert.Equal(new[] { "最强", "最后一条", "第一条" }, Labels(CircleFindFields.FindMode));
        Assert.Equal(new[] { "从黑到白", "从白到黑", "任意极性" }, Labels(CircleFindFields.EdgePolarity));
        // 原厂「初始拟合」只有两项：全局 / 局部。
        Assert.Equal(new[] { "全局", "局部" }, Labels(CircleFindFields.InitType));
        Assert.Equal(new[] { "最小二乘", "huber", "tukey" }, Labels(CircleFindFields.FitFun));
        Assert.Equal("扇环半径", fields[CircleFindFields.RadiusRangeMin].Layout!.PairDisplayName);
        Assert.Equal(CircleFindFields.RadiusRangeMax, fields[CircleFindFields.RadiusRangeMin].Layout!.PairWith);
    }

    [Fact]
    public void Radius_range_defaults_and_validation_follow_the_original_range()
    {
        var s = new CircleFindSettings();
        Assert.Equal(10, s.RadiusRangeMin);
        Assert.Equal(100, s.RadiusRangeMax);
        Assert.Empty(new CircleFindTool().Validate(s));
        Assert.NotEmpty(new CircleFindTool().Validate(new CircleFindSettings { RadiusRangeMin = 200, RadiusRangeMax = 100 }));
        Assert.NotEmpty(new CircleFindTool().Validate(new CircleFindSettings { RadiusRangeMin = 0 }));
        Assert.NotEmpty(new CircleFindTool().Validate(new CircleFindSettings { RadiusRangeMax = 10001 }));
    }

    [Fact]
    public void Roi_and_position_correction_roundtrip_through_declared_fields()
    {
        var tool = new CircleFindTool();
        var source = new CircleFindSettings { RoiType = 6, PositionCorrectionEnabled = true, RadiusRangeMin = 20, RadiusRangeMax = 300 };
        var restored = Assert.IsType<CircleFindSettings>(tool.MaterializeSettings(tool.ReadSettings(source)));
        Assert.Equal(6, restored.RoiType);
        Assert.True(restored.PositionCorrectionEnabled);
        Assert.Equal(20, restored.RadiusRangeMin);
        Assert.Equal(300, restored.RadiusRangeMax);
    }

    [Fact]
    public void Combined_input_settings_display_identities_are_unique()
    {
        // 保存方案时 Domain.Persistence.FrozenToolDeclarations 要求三份契约的字段身份并集唯一；
        // 任一 id 同时出现在执行契约与设置契约里，方案就保存失败（实测报
        // "Combined input, settings and display field identities must be unique."）。
        void Check(string name, ToolSchema execution, ToolSchema settings, ToolSchema display)
        {
            var ids = execution.Inputs.Concat(settings.Inputs).Concat(display.Inputs).Select(port => port.Id).ToArray();
            var duplicated = ids.GroupBy(id => id, StringComparer.Ordinal).Where(group => group.Count() > 1)
                .Select(group => group.Key).ToArray();
            Assert.True(duplicated.Length == 0, $"{name} 重复字段身份：{string.Join(", ", duplicated)}");
        }

        var circle = new CircleFindTool();
        Check("CircleFind", circle.Describe(), circle.SettingsSchema, circle.DisplaySettingsSchema);
        var line = new LineFindTool();
        Check("LineFind", line.Describe(), line.SettingsSchema, line.DisplaySettingsSchema);
    }
}
