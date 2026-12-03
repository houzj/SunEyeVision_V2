using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Tool.LineFind.Runtime;
using Xunit;

namespace SunEyeVision.Tools.Find.Tests;

/// <summary>
/// 直线查找契约面：六必需契约 + 呈现契约 + 运行时预热；字段默认值逐项锚定原厂 parameters.json，
/// 范围/枚举锚定托管 LineFindParam.cs（FindMode 4 值）。算法数值待补证，不验证数值输出。
/// </summary>
public sealed class LineFindDeclarationTests
{
    [Fact]
    public void Runtime_declares_stable_identity_catalog_and_required_contracts()
    {
        var tool = new LineFindTool();
        Assert.Equal("LineFind", tool.ToolId);
        Assert.Equal("直线查找", tool.Catalog.DisplayName);
        Assert.Equal("定位", tool.Catalog.Category);
        Assert.False(string.IsNullOrWhiteSpace(tool.Catalog.Description));
        Assert.Equal("line-find", tool.Catalog.IconKey);
        Assert.IsAssignableFrom<IToolSettingsFields>(tool);
        Assert.IsAssignableFrom<IToolCatalogProvider>(tool);
        Assert.IsAssignableFrom<IToolResultPresentationProvider>(tool);
        Assert.IsAssignableFrom<IToolResultDisplayProvider>(tool);
        Assert.IsAssignableFrom<IToolRuntimeInitialization>(tool);
    }

    [Fact]
    public void Describe_declares_image_roi_fixture_inputs_and_output_ports()
    {
        var schema = new LineFindTool().Describe();
        var byId = schema.Inputs.ToDictionary(port => port.Id);
        Assert.True(byId.ContainsKey(LineFindSchema.ImageInput));
        Assert.Equal(TypeRef.ResourceOf(ResourceKind.Image), byId[LineFindSchema.ImageInput].Type);
        Assert.True(byId[LineFindSchema.ImageInput].Required);
        Assert.False(byId[LineFindSchema.RoiInput].Required);
        Assert.True(byId[LineFindSchema.FixtureInput].Nullable);
        Assert.Equal(LineFindSchema.ImageInput, schema.WorkflowImageInputId);
        Assert.Equal(LineFindSchema.Outputs, new LineFindTool().ResultSchema.Outputs);
    }

    [Fact]
    public void Settings_defaults_match_original_parameters_json()
    {
        var s = new LineFindSettings();
        Assert.Equal(0, s.RoiType);
        Assert.False(s.PositionCorrectionEnabled);
        Assert.Equal(1, s.FindMode);
        Assert.Equal(3, s.EdgePolarity);
        Assert.Equal(15, s.EdgeStrength);
        Assert.Equal(2, s.KernelSize);
        Assert.Equal(20, s.RayNum);
        Assert.False(s.RevertFindOrient);
        Assert.False(s.AngleNormalization);
        Assert.False(s.LineAngleEnable);
        Assert.Equal(0d, s.ExpectAngle);
        Assert.Equal(180d, s.RotateTolerance);
        Assert.Equal(0, s.RejectNum);
        Assert.Equal(5, s.RejectDist);
        Assert.Equal(5, s.RegionWidth);
        Assert.Equal(2, s.InitType);
        Assert.Equal(2, s.FitFun);
        Assert.Equal(2, s.FitPointsLimitLow);
        Assert.Equal(200, s.FitPointsLimitHigh);
        Assert.Equal(-180d, s.AngleLimitLow);
        Assert.Equal(180d, s.AngleLimitHigh);
        Assert.Equal(0d, s.ScoreLimitLow);
        Assert.Equal(9999d, s.ScoreLimitHigh);
    }

    [Fact]
    public void Default_settings_pass_admission_and_out_of_range_is_rejected()
    {
        var tool = new LineFindTool();
        Assert.Empty(tool.Validate(new LineFindSettings()));
        Assert.NotEmpty(tool.Validate(new LineFindSettings { FindMode = 5 })); // 原厂 FindMode 仅 1-4
        Assert.NotEmpty(tool.Validate(new LineFindSettings { EdgeStrength = 0 }));
        Assert.NotEmpty(tool.Validate(new LineFindSettings { RayNum = 1 }));
        Assert.NotEmpty(tool.Validate(new LineFindSettings { RegionWidth = 101 }));
        Assert.NotEmpty(tool.Validate(new LineFindSettings { AngleLimitEnable = true, AngleLimitLow = 100, AngleLimitHigh = -100 }));
    }

    [Fact]
    public void Settings_roundtrip_through_declared_fields()
    {
        var tool = new LineFindTool();
        var source = new LineFindSettings { FindMode = 4, EdgeStrength = 90, RayNum = 33, FitFun = 1,
            LineAngleEnable = true, ExpectAngle = 45, AngleLimitEnable = true, AngleLimitLow = -30, AngleLimitHigh = 30 };
        var values = tool.ReadSettings(source);
        var restored = Assert.IsType<LineFindSettings>(tool.MaterializeSettings(values));
        Assert.Equal(source.FindMode, restored.FindMode);
        Assert.Equal(source.EdgeStrength, restored.EdgeStrength);
        Assert.Equal(source.RayNum, restored.RayNum);
        Assert.Equal(source.FitFun, restored.FitFun);
        Assert.Equal(source.ExpectAngle, restored.ExpectAngle);
        Assert.Equal(source.AngleLimitLow, restored.AngleLimitLow);
    }

    [Fact]
    public void Result_projection_and_display_declarations_are_valid()
    {
        var tool = new LineFindTool();
        Assert.Empty(tool.ResultProjection.Validate(tool.ResultSchema));
        tool.ResultDisplay.Validate(tool.ResultSchema);
        Assert.Equal(ResultProjectionKind.StandardTable, tool.ResultProjection.Kind);
        // 原厂结果表列 LineStartPointX/Y、LineEndPointX/Y、LineAngle、LineFitError（取证文档 13.12）。
        Assert.Equal(6, tool.ResultProjection.Columns.Count);
    }


    [Fact]
    public void Display_page_declares_the_seven_original_rows_without_text()
    {
        // Show Text 只是渲染默认值：契约里保留，参数页由 LineFindDisplayUi 抑制（UI 用例验）。
        var rows = LineFindResultDisplay.Schema.Presentation!.Fields
            .Where(field => field.FieldId.EndsWith(".visible", StringComparison.Ordinal)
                && !field.FieldId.StartsWith(LineFindResultDisplay.Text + ".", StringComparison.Ordinal))
            .OrderBy(field => field.Order)
            .Select(field => field.DisplayName)
            .ToArray();
        Assert.Equal(new[]
        {
            "线结果", "贯穿线", "轮廓点", "检测区域", "卡尺框", "卡尺框检测区",
            "基准点", "运行点", "屏蔽区多边形"
        }, rows);
        // 原厂没有「文本」行（13.7）；Show Text 保留为渲染默认值且默认不显示。
        Assert.DoesNotContain("文本", rows);
        Assert.False(LineFindResultDisplay.Defaults()
            .Get<bool>(LineFindResultDisplay.Field(LineFindResultDisplay.Text, "visible")));
        // 卡尺框粗细按原厂界面读数 1.00（13.14 用户裁决）。
        Assert.Equal(1d, LineFindResultDisplay.Defaults()
            .Get<double>(LineFindResultDisplay.Field(LineFindResultDisplay.CaliperBox, "width")));
        // 贯穿线默认闭眼（Display.xml IsDisplay=false）。
        Assert.False(LineFindResultDisplay.Defaults()
            .Get<bool>(LineFindResultDisplay.Field(LineFindResultDisplay.ThroughLine, "visible")));
    }

    [Fact]
    public void Outputs_declare_the_original_caliper_roi_and_blind_polygon_members()
    {
        var outputs = new LineFindTool().ResultSchema.Outputs.ToDictionary(port => port.Id);
        Assert.True(outputs.ContainsKey(LineFindSchema.CaliperBoxOutput));
        Assert.True(outputs.ContainsKey(LineFindSchema.DetectCaliperBoxOutput));
        Assert.True(outputs.ContainsKey(LineFindSchema.RoiOutput));
        Assert.True(outputs.ContainsKey(LineFindSchema.BlindPointNum));
        Assert.True(outputs.ContainsKey(LineFindSchema.BlindPoints));
        Assert.True(outputs.ContainsKey(LineFindSchema.BlindStrings));
        Assert.Equal(ValueShape.Sequence, outputs[LineFindSchema.CaliperBoxOutput].Type.Shape);
    }


    [Fact]
    public void Graphic_shape_follows_the_original_object_type()
    {
        // 原厂 IMVSLineFindModuDisplay.xml:18「Line Result」Type="line"：主图形按直线绘制。
        var descriptor = LineFindResultDisplay.Descriptor;
        Assert.Equal("line", Assert.Single(descriptor.Line!.MemberFieldPath));
        Assert.Null(descriptor.Circle);
        descriptor.Validate(new LineFindTool().ResultSchema);
        var wrong = new ResultDisplayDescriptor(descriptor.Rows, descriptor.Identity, descriptor.Rectangle,
            descriptor.GeometrySource, descriptor.TextValue, descriptor.Passed,
            selectedRectangleColor: descriptor.SelectedRectangleColor, centroid: descriptor.Centroid,
            line: new(LineFindSchema.Rows, new[] { "rectangle" }));
        Assert.Throws<ArgumentException>(() => wrong.Validate(new LineFindTool().ResultSchema));
    }

    [Fact]
    public void Display_page_composition_suppresses_the_text_row_and_groups_every_graphic()
    {
        var options = SunEyeVision.Tool.LineFind.Wpf.Views.LineFindDisplayUi.Configure(new SunEyeVision.Plugin.Wpf.Presenters.Parameters.ToolSettingsViewOptions());
        // 原厂没有「文本」行：Show Text 的八个字段全部不进参数页。
        foreach (var role in new[] { "visible", "content", "ok", "ng", "size", "opacity", "x", "y" })
            Assert.Contains(LineFindResultDisplay.Field(LineFindResultDisplay.Text, role), options.SuppressedFieldRows!);
        Assert.Equal(new[]
        {
            LineFindResultDisplay.Line, LineFindResultDisplay.ThroughLine, LineFindResultDisplay.Outline,
            LineFindResultDisplay.CheckZone, LineFindResultDisplay.CaliperBox, LineFindResultDisplay.DetectCaliperBox,
            LineFindResultDisplay.ReferencePoint, LineFindResultDisplay.RunPoint, LineFindResultDisplay.BlindZone
        }, options.GraphicDisplays!.Select(option => option.GroupId).ToArray());
        // 基准点/运行点随「位置修正」开关显隐（13.11 实机：7 行 → 9 行）。
        Assert.Equal(new FieldCondition(LineFindFields.PositionCorrectionEnabled, true),
            Assert.Single(options.ParentConditions![LineFindResultDisplay.Field(LineFindResultDisplay.RunPoint, "visible")]));
    }


    [Fact]
    public void Caliper_count_row_is_declared_as_the_geometry_member_editor()
    {
        var roi = Assert.IsType<RoiEditDeclaration>(new LineFindTool().RoiEdit);
        // 原厂 RayNum 行带 ROIBindingPath=CaliperNum（Integer_CircleFind.cs:14-27）。
        Assert.Equal(LineFindFields.RayNum, roi.CaliperCountFieldId);
        var fields = LineFindFields.Schema.Presentation!.Fields.ToDictionary(field => field.FieldId);
        Assert.Equal(2, fields[LineFindFields.RayNum].Layout!.Minimum);
        Assert.Equal(1000, fields[LineFindFields.RayNum].Layout!.Maximum);
    }

    [Fact]
    public void Display_settings_expose_all_original_image_view_items()
    {
        var tool = new LineFindTool();
        var defaults = tool.CreateDisplaySettings();
        Assert.NotEmpty(defaults.CopyValues());
        Assert.NotEmpty(tool.DisplaySettingsSchema.Inputs);
        tool.ResultDisplay.Validate(tool.ResultSchema);
    }

    [Fact]
    public void Algorithm_pending_capability_and_session_are_explicit()
    {
        var tool = new LineFindTool();
        Assert.NotNull(tool.CreateSession());
        Assert.Contains("halcon", tool.Capabilities().ResourceKeys);
    }

    [Fact]
    public void Roi_declaration_is_the_single_line_caliper_without_full_screen()
    {
        var tool = new LineFindTool();
        var roi = Assert.IsType<RoiEditDeclaration>(tool.RoiEdit);

        // 原厂 IMVSLineFindModuAlgorithmTab.xml:21 的 ROISelection 只有 LineCaliper。
        Assert.Equal(new[] { "LineCaliper" }, roi.RoiShapes);
        // FullScreenEnable=False：形状行不提供「整图」按钮（13.3 实机）。
        Assert.False(roi.FullScreenEnable);
        // 原厂 InheritWayGroup 两档（Group.xml:983-1000）。
        Assert.Equal(new[] { 0, 1 }, roi.InheritOptions.Select(option => option.Slot).ToArray());
        Assert.Equal(new[] { "RunParam_By Region", "RunParam_By Parameter" },
            roi.InheritOptions.Select(option => option.LabelKey).ToArray());
        Assert.False(roi.ShowAnnulusSource);
        Assert.Contains(roi.Groups, group => group.IsMask);
        Assert.NotNull(roi.Assist);
        Assert.Contains(tool.SettingsSchema.Inputs, port => port.Id == LineFindFields.RoiType);
        // 文档字段只在执行契约声明一次（设置契约重复会破坏保存时的身份唯一性）。
        Assert.Contains(tool.Describe().Inputs, port => port.Id == roi.DocumentFieldId);
        Assert.DoesNotContain(tool.SettingsSchema.Inputs, port => port.Id == roi.DocumentFieldId);
    }

    [Fact]
    public void Run_page_is_flat_with_five_advanced_rows_and_conditional_angle_rows()
    {
        var fields = LineFindFields.Schema.Presentation!.Fields
            .Where(field => field.Layout?.Page == "运行参数")
            .OrderBy(field => field.Order)
            .ToArray();

        Assert.Equal(new[]
        {
            LineFindFields.FindMode, LineFindFields.EdgePolarity, LineFindFields.EdgeStrength,
            LineFindFields.KernelSize, LineFindFields.RayNum, LineFindFields.RevertFindOrient,
            LineFindFields.AngleNormalization, LineFindFields.RejectNum,
            LineFindFields.RejectDist, LineFindFields.RegionWidth, LineFindFields.InitType,
            LineFindFields.FitFun, LineFindFields.LineAngleEnable,
            LineFindFields.ExpectAngle, LineFindFields.RotateTolerance
        }, fields.Select(field => field.FieldId).ToArray());

        Assert.All(fields.Where(field => field.Layout!.Advanced == false),
            field => Assert.True(field.Layout!.NoHeader));
        // 13.6 实机：折叠 5 行，角度拟合约束也在折叠区内，默认关。
        Assert.Equal(new[]
        {
            LineFindFields.RejectDist, LineFindFields.RegionWidth, LineFindFields.InitType,
            LineFindFields.FitFun, LineFindFields.LineAngleEnable
        }, fields.Where(field => field.Layout!.Advanced).Select(field => field.FieldId)
            .Except(new[] { LineFindFields.ExpectAngle, LineFindFields.RotateTolerance }).ToArray());
        // 原厂 LineAngleEnable 触发器：True 时显示期望直线角度 / 直线角度容忍范围。
        foreach (var id in new[] { LineFindFields.ExpectAngle, LineFindFields.RotateTolerance })
            Assert.Equal(new FieldCondition(LineFindFields.LineAngleEnable, true),
                fields.Single(field => field.FieldId == id).Layout!.VisibleWhen);
    }

    [Fact]
    public void Original_texts_and_choice_sets_are_used()
    {
        var fields = LineFindFields.Schema.Presentation!.Fields.ToDictionary(field => field.FieldId);
        string[] Labels(string id) => fields[id].ChoiceLabels!.Values.ToArray();

        // 原厂枚举键：RunParam_Max / First Edge / RunParam_Last / RunParam_Close To Mid。
        Assert.Equal(new[] { "最强", "第一条", "最后一条", "接近中线" }, Labels(LineFindFields.FindMode));
        Assert.Equal(new[] { "从黑到白", "从白到黑", "任意极性" }, Labels(LineFindFields.EdgePolarity));
        Assert.Equal(new[] { "全局", "局部" }, Labels(LineFindFields.InitType));
        Assert.Equal(new[] { "最小二乘", "huber", "tukey" }, Labels(LineFindFields.FitFun));
        Assert.Equal("直线查找反向", fields[LineFindFields.RevertFindOrient].DisplayName);
        Assert.Equal("角度归一化", fields[LineFindFields.AngleNormalization].DisplayName);
        Assert.Equal("角度拟合约束", fields[LineFindFields.LineAngleEnable].DisplayName);
        Assert.Equal("期望直线角度", fields[LineFindFields.ExpectAngle].DisplayName);
        Assert.Equal("直线角度容忍范围", fields[LineFindFields.RotateTolerance].DisplayName);
    }

    [Fact]
    public void Roi_and_position_correction_roundtrip_through_declared_fields()
    {
        var tool = new LineFindTool();
        var source = new LineFindSettings { RoiType = 5, PositionCorrectionEnabled = true };
        var restored = Assert.IsType<LineFindSettings>(tool.MaterializeSettings(tool.ReadSettings(source)));
        Assert.Equal(5, restored.RoiType);
        Assert.True(restored.PositionCorrectionEnabled);
    }
}
