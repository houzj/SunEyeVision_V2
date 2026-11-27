using System.Windows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 像素统计参数页与原件 <c>IMVSPixelCountModuVA</c> 的对照回归（注意是 VA 模块：
/// ToolItemInfo 无 isVisible=false；非 VA 的 IMVSPixelCountModu 在工具箱里是隐藏的）。
/// 页签三个、运行参数是区间列表面板、判定开关与 ROI 组可操作。
/// </summary>
[Collection("Editor commit UI")]
[Trait("Tool", "PixelCount")]
public sealed class PixelCountParameterInteractionTests
{
    [Fact]
    public void Parameter_page_keeps_the_three_original_tabs()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
            Assert.Equal(new[] { "基本参数", "运行参数", "结果显示" }, session.TabHeaders));

    [Fact]
    public void Run_page_shows_one_threshold_range_row()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            session.SelectPage(1);
            // 原厂 Tab_Run Params 是 TabType=1 面板（PixelModuRangeConfigList）：
            // 标题「阈值范围」+ 区间行列表 + 底部命令条，没有单独的“区间数量”行。
            Assert.Single(VisibleRangeRows(session));
        });

    /// <summary>
    /// 原厂 <c>InputMaskImageGroup</c> 的 <c>ROIAreaType</c> 触发器（Group.xml:2660-2670）：
    /// 区域类型取「图像类型」时，ROI 选择、屏蔽区与「位置修正」一并隐藏。
    /// 本方此前只按同一触发器收起了 ROI 选择与屏蔽区，位置修正行仍常驻，
    /// 导致基本参数页比原厂多一行。
    /// </summary>
    [Fact]
    public void Image_area_type_hides_the_position_correction_row()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            var area = session.Row("input.roi.area-type");
            var positionCorrection = session.Row("roi.position-correction");
            Assert.True(positionCorrection.IsVisible);

            session.AssertEditAccepted("input.roi.area-type", 1L);
            Assert.False(positionCorrection.IsVisible);

            session.AssertEditAccepted("input.roi.area-type", 0L);
            Assert.True(positionCorrection.IsVisible);
            Assert.Equal(0L, ((ConstantSetting)area.Setting).Value);
        });

    /// <summary>
    /// 原厂运行参数页只有「阈值范围」标题、区间行列表和底部命令条
    /// （IMVSPixelCountModuVAControl.UI/RangeConfigListPanel.xaml:17-39）。
    /// 命令条必须能真实增减区间条数：此前它挂在工具自定义模板行上，
    /// 写值落到「模板值提案与行模板不匹配」异常被吞掉，表现为点了没反应。
    /// </summary>
    [Fact]
    public void Run_page_command_bar_adds_and_removes_range_rows()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            session.SelectPage(1);
            var add = UiRuntime.Visuals<System.Windows.Controls.Button>(session.Window.Editor)
                .Single(button => System.Windows.Automation.AutomationProperties.GetName(button) == "增加阈值区间");
            var remove = UiRuntime.Visuals<System.Windows.Controls.Button>(session.Window.Editor)
                .Single(button => System.Windows.Automation.AutomationProperties.GetName(button) == "删除阈值区间");

            // 原厂初始只有一条区间，删除按钮不出（DelEnable）。
            Assert.Single(VisibleRangeRows(session));
            Assert.Equal(Visibility.Collapsed, remove.Visibility);
            // 原厂命令条在区间列表下方（RangeConfigListPanel.xaml:25-39：列表在第 1 行、命令条第 2 行）。
            Assert.True(add.TransformToAncestor(session.Window).Transform(new System.Windows.Point(0, 0)).Y
                > VisibleRangeRows(session)[0].TransformToAncestor(session.Window).Transform(new System.Windows.Point(0, 0)).Y);

            add.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            session.Reload();
            Assert.Equal(2, VisibleRangeRows(session).Count);

            remove.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            session.Reload();
            Assert.Single(VisibleRangeRows(session));
        });

    /// <summary>运行参数页当前可见的区间行（按原厂行身份 range.{i}.min 定位）。</summary>
    private static IReadOnlyList<FrameworkElement> VisibleRangeRows(ProbeSession session)
        => UiRuntime.Visuals<FrameworkElement>(session.Window.Editor)
            .Where(element => element.Tag is string tag && tag.StartsWith("range.", StringComparison.Ordinal)
                && tag.EndsWith(".min", StringComparison.Ordinal) && element.IsVisible)
            .ToArray();

    /// <summary>
    /// 原厂 VA 的 ResultShow 图像显示只有 CheckZone 与 ResutlText 两项：
    /// FixtureInitPoint / FixtureRunPoint 标 CustomVisible="False"（参数页不出这两行，
    /// 对象仍在 Display.xml 里）；ResutlText 标 PanVisible="False"（行在、只出眼睛）。
    /// </summary>
    [Fact]
    public void Result_page_shows_only_the_detection_zone_and_the_text_eye()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            session.SelectPage(2);
            var labels = UiRuntime.Visuals<System.Windows.Controls.TextBlock>(session.Window.Editor)
                .Where(block => block.IsVisible && block.Text.Length > 0)
                .Select(block => block.Text)
                .ToArray();
            Assert.Contains("检测区域", labels);
            Assert.Contains("文本", labels);
            Assert.DoesNotContain("基准点", labels);
            Assert.DoesNotContain("运行点", labels);
        });

    /// <summary>
    /// 原厂 <c>Assist0</c> 的第二条 MultiTrigger（Group.xml:282-357，or 逻辑：
    /// <c>CurValue==False</c> 或 <c>CustomVisible==False</c>）要求清空修正信息与各修正点来源，
    /// 不是只把界面折叠。此处验证 ClearValues 真的把已有取值写回为空。
    /// </summary>
    [Fact]
    public void Position_correction_clear_nulls_information_and_assist_sources()
        => UiRuntime.Run(() =>
        {
            var writes = new Dictionary<string, ParameterSetting>(StringComparer.Ordinal);

            DeclaredFieldRow Source(string id, string label) => new(
                new Port(id, DataType.Text, Required: false, EditModes: FieldEditModes.Reference),
                label, new ConstantSetting("已绑定"), setting => writes[id] = setting);

            var mode = new DeclaredFieldRow(
                new Port("pose.mode", DataType.Integer, Required: false, EditModes: FieldEditModes.Constant),
                "选择方式", new ConstantSetting(1L), _ => { });
            var information = Source("pose.info", "修正信息");
            using var assist = new NativeAssistUiDraftControls(mode, information,
                new (int Mode, Func<DeclaredFieldRow> Create)[] { (1, () => Source("pose.base", "基准点")) });

            var basePoint = Assert.Single(
                UiRuntime.Visuals<DeclaredFieldRow>(assist).Where(row => row.FieldId == "pose.base"));
            Assert.IsType<ConstantSetting>(information.Setting);

            assist.SetPositionCorrectionEnabled(false);
            assist.ClearValues();

            Assert.IsType<UnsetSetting>(information.Setting);
            Assert.IsType<UnsetSetting>(basePoint.Setting);
            Assert.Equal(typeof(UnsetSetting), writes["pose.info"].GetType());
        });

    [Fact]
    public void Judge_switches_toggle_without_validation_errors()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            session.SelectPage(2);
            Assert.Equal(false, ((ConstantSetting)session.Row("limit.count.enabled").Setting).Value);
            session.AssertEditAccepted("limit.count.enabled", true);
            Assert.Equal(true, ((ConstantSetting)session.Row("limit.count.enabled").Setting).Value);

            Assert.Equal(false, ((ConstantSetting)session.Row("limit.ratio.enabled").Setting).Value);
            session.AssertEditAccepted("limit.ratio.enabled", true);
            Assert.Equal(true, ((ConstantSetting)session.Row("limit.ratio.enabled").Setting).Value);
        });

    [Fact]
    public void Roi_creation_switches_to_the_four_original_inheritance_modes()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            Assert.Equal(0L, ((ConstantSetting)session.Row("roi-creation").Setting).Value);
            session.AssertEditAccepted("roi-creation", 1L);

            var inherit = session.Row("roi-inheritance");
            Assert.True(inherit.IsVisible);
            // 原厂 InheritWayGroup2：按矩形区域 / 按矩形参数 / 按圆形区域 / 按圆形参数。
            Assert.Equal(4, ((FieldRowModel)inherit.Content).EnumEntrysA.Count);
            Assert.True(session.Row("input.roi.rectangle").IsVisible);
        });

    /// <summary>
    /// 原厂 InheritWayGroup2 固定四档（Group.xml:1308-1333）。此前本方只声明两档，
    /// 控件仍按四档渲染，选第三、四档（按圆形区域 / 按圆形参数）时按索引取模式值越界，radio 点了不动。
    /// </summary>
    [Fact]
    public void Inheritance_mode_switches_to_the_circle_modes()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            session.AssertEditAccepted("roi-creation", 1L);

            // 第三档：按圆形区域。
            session.AssertEditAccepted("roi-inheritance", 2L);
            Assert.True(session.Row("input.roi.annulus").IsVisible);

            // 第四档：按圆形参数 —— 出圆形参数行（圆中心X/内径…），区域来源行收起。
            session.AssertEditAccepted("roi-inheritance", 3L);
            Assert.True(session.Row("input.roi.annulus.center-x").IsVisible);
        });
}
