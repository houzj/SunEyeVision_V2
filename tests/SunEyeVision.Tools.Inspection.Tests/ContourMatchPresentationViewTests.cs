using System.Runtime.Versioning;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Tool.ContourMatch.Runtime;
using SunEyeVision.Tool.ContourMatch.Wpf.Views;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Tools.Inspection.Tests.Fixtures;
using Xunit;

namespace SunEyeVision.Tools.Inspection.Tests;

/// <summary>
/// 呈现层契约的端到端验证：参数页必须能按正式声明组装（输入区、图形分组完整消费、文本坐标注册），
/// 结果页必须能用正式输出声明构建。历史上这三类缺一项都会在宿主里抛异常导致参数页组装失败。
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class ContourMatchPresentationViewTests
{
    private static void OnSta(Action action) => WpfPresentationHost.Run(action);

    [Fact]
    public void Parameter_view_binds_the_formal_draft_without_throwing()
    {
        OnSta(() =>
        {
            var context = EditorFixture.ContourMatch();
            var editor = new ContourMatchParameterEditor(context.Draft, context.Options);
            try
            {
                Assert.True(editor.ReadyTask.IsCompleted);
                Assert.NotNull(editor.View);
                Assert.False(editor.HasInvalidInput);
            }
            finally
            {
                editor.Dispose();
            }
        });
    }

    /// <summary>
    /// 模板配置窗口的数据模型必须能从正式草稿加载，枚举字段按枚举名解析。
    /// 历史问题：枚举字段用属性名查声明（传入的是 field:GUID 标识）会抛"未映射的字段"，导致创建模板直接崩溃。
    /// </summary>
    [Fact]
    public void Template_config_data_loads_enum_fields_from_formal_draft()
    {
        OnSta(() =>
        {
            var context = EditorFixture.ContourMatch();
            var data = new TemplateConfigData(context.Draft, null, () => { }, () => { }, () => { },
                SunEyeVision.Plugin.Contracts.RoiDocumentValue.Empty, null);
            // 测试直接驱动命令接缝，不能让建模失败框弹进测试宿主（会阻塞并弹到桌面）。
            data.SuppressDialogs = true;
            Assert.NotNull(data.ItemsData);
            Assert.InRange(data.PyramidScaleFlag, 0, 1);
            Assert.InRange(data.EdgeThresholdFlag, 0, 1);
        });
    }

    [Fact]
    public void Clearing_template_masks_marks_both_layers_as_explicit_current_state()
    {
        OnSta(() =>
        {
            var context = EditorFixture.ContourMatch();
            var data = new TemplateConfigData(context.Draft, null, () => { }, () => { }, () => { },
                SunEyeVision.Plugin.Contracts.RoiDocumentValue.Empty, null);

            data.ClearEraseMask();
            var snapshot = data.CaptureMaskSnapshot();

            Assert.True(snapshot.EraseMaskSpecified);
            Assert.True(snapshot.PaintMaskSpecified);
            Assert.Null(snapshot.EraseMask);
            Assert.Null(snapshot.PaintMask);
        });
    }

    [Fact]
    public void Result_view_builds_from_the_formal_output_declaration()
    {
        OnSta(() =>
        {
            var tool = new ContourMatchTool();
            var view = new ContourMatchResultView(tool.ResultSchema, tool.ResultProjection);
            try
            {
                Assert.NotNull(view.View);
                Assert.NotEmpty(view.Sources);
            }
            finally
            {
                view.Dispose();
            }
        });
    }

    [Fact]
    public void Template_commands_cover_roi_list_clear_history_visibility_and_lock_contract()
    {
        OnSta(() =>
        {
            var context = EditorFixture.ContourMatch();
            RecordValue? accepted = null;
            var data = new TemplateConfigData(context.Draft, null, () => { }, () => { }, () => { },
                SunEyeVision.Plugin.Contracts.RoiDocumentValue.Empty, null,
                document => accepted = document);
            data.SuppressDialogs = true;

            // 原厂工具栏的每条命令都必须有可执行接缝。
            Assert.NotNull(data.SelectCurImageCommand);
            Assert.NotNull(data.SelectOtherImageCommand);
            Assert.NotNull(data.SaveCommand);
            Assert.NotNull(data.MatchCommand);
            Assert.NotNull(data.ClearCommand);
            Assert.NotNull(data.BackStepCommand);
            Assert.NotNull(data.ForwardStepCommand);
            Assert.NotNull(data.RadioButtonCommand);
            Assert.NotNull(data.IsUsePenCommand);
            Assert.NotNull(data.RubberCommand);
            Assert.NotNull(data.Rubber2Command);
            Assert.NotNull(data.AddROICommand);
            Assert.NotNull(data.DeleteCommand);
            Assert.NotNull(data.GirdMouseDownCommand);
            Assert.NotNull(data.ZoomOrgBtnCommand);
            Assert.NotNull(data.ZoomFullBtnCommand);
            Assert.NotNull(data.ConfirmCommand);

            data.RadioButtonCommand.Execute("hikFrame");
            var roi = new RectRoiItem { CenterPoint = new Point(20, 10), Width = 10, Height = 8 };
            data.AddROICommand.Execute(roi);
            Assert.Single((IList)data.ItemsData);
            Assert.Equal(20, data.FixPointX);
            Assert.Equal(10, data.FixPointY);

            // Eye/Sign 改动必须进入确认文档；这是原厂列表两个可编辑列的持久化合同。
            roi.Visible = false;
            data.ConfirmCommand.Execute(null);
            var acceptedDocument = Assert.IsType<RecordValue>(accepted);
            var inspectionItem = SunEyeVision.Plugin.Contracts.RoiDocumentValue.Items(acceptedDocument, SunEyeVision.Plugin.Contracts.RoiDocumentValue.Inspection);
            Assert.Single(inspectionItem);
            Assert.False(inspectionItem[0].Get<bool>("visible"));
            // Sign 的切换仍要能改变列表语义；放在确认后验证，避免把唯一 ROI 变成
            // 原厂禁止建模的“只有屏蔽样本”状态，测试不应弹出模态错误框。
            roi.SignIndex = 1;
            Assert.Equal(1, roi.SignIndex);
            // 渲染用的 Sign 是 bool?（原厂 IROISign），必须跟着列表下标同步。
            Assert.False(roi.Sign);

            // 清空和撤销/重做作用于同一份 ROI 文档历史。
            data.ClearCommand.Execute(null);
            Assert.Empty((IList)data.ItemsData);
            data.BackStepCommand.Execute(null);
            Assert.Single((IList)data.ItemsData);
            data.ForwardStepCommand.Execute(null);
            Assert.Empty((IList)data.ItemsData);

            data.IsUsePen = true;
            data.IsUsePenCommand.Execute(null);
            Assert.True(data.IsUsePen);
            Assert.Empty((IList)data.ItemsData);
        });
    }

    /// <summary>
    /// 参数页 UI 结构必须与原厂 IMVSContourMatchModuAlgorithmTab.xml 一致。
    /// 历史教训：只断言「构造不抛异常」会漏掉整组控件缺失（ROI区域 全丢）、
    /// 输入行渲染成只读文本框（原厂是 EnumerationG 下拉）、单选组退化成下拉等结构性问题——
    /// 这些场景下现有断言全部为绿。
    /// </summary>
    [Fact]
    public void Parameter_view_structure_matches_original_categories()
    {
        OnSta(() =>
        {
            var context = EditorFixture.ContourMatch();
            var editor = new ContourMatchParameterEditor(context.Draft, context.Options);
            try
            {
                // 测试宿主不在窗口里：必须显式 measure/arrange，否则模板未展开、视觉树为空。
                editor.View.Measure(new Size(1200, 900));
                editor.View.Arrange(new Rect(0, 0, 1200, 900));
                editor.View.UpdateLayout();

                // 原件 4 个 Tab：Basic Params / Feature Template / Run Params / ResultShow。
                var tabs = Descendants(editor.View).OfType<TabControl>().FirstOrDefault();
                Assert.NotNull(tabs);
                Assert.Equal(4, tabs!.Items.Count);
                Assert.Equal(new[] { "基本参数", "特征模板", "运行参数", "结果显示" },
                    tabs.Items.Cast<TabItem>().Select(item => item.Header?.ToString()).ToArray());

                // 基本参数页必须有 ROI 分组（原件 Category Name="Tab_ROI Area"，7 个控件）。
                // 缺整组时下面这条失败；这正是「只有输入图像」的表现。
                Assert.Contains("ROI区域", Texts(editor.View));
                // 原件 ROI区域 是单个 Category：标题只能出现一次。
                // AddToGroup 找不到分组元数据会 new NativeParameterGroup，导致每个控件各自成组、
                // 标题重复渲染（实测出现过 3 次）。
                Assert.Equal(1, Texts(editor.View).Count(text => text == "ROI区域"));
                // 输入行（FlatNative 下由 TakeField 移入设置页）必须仍落在「图像输入」分组。
                Assert.Contains("图像输入", Texts(editor.View));
                // 图像输入行必须是图像源下拉（原件 EnumerationG），不是只读文本框。
                Assert.True(Descendants(editor.View).OfType<ComboBox>().Any(),
                    "基本参数页缺少图像源选择器（原件该行是 EnumerationG 下拉）。");

                // 运行参数页：原件 RangeScaleType 是 RadioSelecterEx2（两项横排单选）。
                tabs.SelectedIndex = 2;
                editor.View.UpdateLayout();
                Assert.Contains("尺度范围XY", Texts(editor.View));
            }
            finally
            {
                editor.Dispose();
            }
        });
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            yield return child;
            foreach (var descendant in Descendants(child)) yield return descendant;
        }
    }

    private static IEnumerable<string> Texts(DependencyObject root)
        => Descendants(root).OfType<TextBlock>().Select(block => block.Text ?? string.Empty);
}
