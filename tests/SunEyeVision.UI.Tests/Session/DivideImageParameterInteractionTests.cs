using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.UI.Services.Editing;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 划片拆分参数页与原件 <c>IMVSDivideImageModuAlgorithmTab.xml</c> 的对照回归：
/// 页签只有基本参数/运行参数（ResultShow 在原件 :85-103 整段注释）、
/// ROI 创建可在绘制/继承之间切换、位置修正开关写入不被宿主校验拒绝。
/// 这些都在真实节点会话里装配，单测桩无法替代。
/// </summary>
[Collection("Editor commit UI")]
public sealed class DivideImageParameterInteractionTests
{
    [Fact]
    public void Parameter_page_shows_only_the_two_original_tabs()
    {
        WithEditor((window, _) =>
        {
            var tabs = Tabs(window);
            Assert.Equal(new[] { "基本参数", "运行参数" },
                tabs.Items.OfType<TabItem>().Select(item => item.Header?.ToString()).ToArray());
        });
    }

    [Fact]
    public void Roi_creation_switches_between_draw_and_inherit()
    {
        WithEditor((window, rows) =>
        {
            var creation = rows.Single(row => row.FieldId == "roi-creation");
            var inherit = rows.Single(row => row.FieldId == "roi-inheritance");
            Assert.Equal(0L, ((ConstantSetting)creation.Setting).Value);
            Assert.False(inherit.IsVisible);

            Assert.True(creation.TrySetConstant(1L), creation.Error);
            window.UpdateLayout();
            UiRuntime.Pump();

            Assert.Equal(1L, ((ConstantSetting)creation.Setting).Value);
            Assert.Equal("", creation.Error);
            Assert.True(inherit.IsVisible);
            // 原厂继承方式 = 按区域时只显示区域来源行（Group.xml InheritWayGroup CurValue=0 → Region）。
            Assert.True(rows.Single(row => row.FieldId == "input.roi.rectangle").IsVisible);
        });
    }

    [Fact]
    public void Position_correction_toggles_and_reveals_the_assist_rows()
    {
        WithEditor((window, rows) =>
        {
            var correction = rows.Single(row => row.FieldId == "roi.position-correction");
            Assert.Equal(false, ((ConstantSetting)correction.Setting).Value);

            Assert.True(correction.TrySetConstant(true), correction.Error);
            window.UpdateLayout();
            UiRuntime.Pump();

            Assert.Equal(true, ((ConstantSetting)correction.Setting).Value);
            Assert.Equal("", correction.Error);
            // 原厂 AssistGroup（Group.xml Assist0）为 True 时显示选择方式与基准点/运行点。
            Assert.True(rows.Single(row => row.FieldId == "input.pose.mode").IsVisible);
        });
    }

    private static TabControl Tabs(RuntimeToolEditorWindow window)
        => UiRuntime.Visuals<TabControl>(window.Editor).First();

    private static void WithEditor(Action<RuntimeToolEditorWindow, DeclaredFieldRow[]> verify)
    {
        if (System.Windows.Application.Current is null) SunEyeVision.TestShared.WpfTestDispatcher.RequireHiddenDesktop();
        UiRuntime.Run(() =>
        {
            using var fixture = new DocumentUiFixture();
            var node = fixture.Add("DivideImage", 320, 240);
            fixture.Main.SelectedNode = node;
            fixture.Main.OpenDebugWindowCommand.Execute(node);
            UiRuntime.Pump();
            var window = System.Windows.Application.Current.Windows.OfType<RuntimeToolEditorWindow>().Single();
            try
            {
                UiRuntime.AwaitEditorReady(window);
                window.UpdateLayout();
                UiRuntime.Pump();
                var rows = UiRuntime.Visuals<DeclaredFieldRow>(window.Editor).ToArray();
                Assert.NotEmpty(rows);
                verify(window, rows);
            }
            finally { window.Close(); }
        });
    }
}
