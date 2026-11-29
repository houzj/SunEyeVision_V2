using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.ParameterDeclarations;
using SunEyeVision.Plugin.Wpf;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using Xunit;

namespace SunEyeVision.UI.Tests.ParameterDeclarations;

/// <summary>
/// 编译产物在真实 WPF 组装链里的渲染验证（S1-d）。
/// 目的：证明只用声明资产就能让现有参数页控件生成页签、普通行与区间行，
/// 不依赖任何工具自写编辑器。
/// </summary>
[Collection("Editor commit UI")]
[Trait("Scope", "Framework")]
public sealed class ParameterDeclarationRenderTests
{
    // 注意：合并运行时 AppContext.BaseDirectory 会指向产品 Release 目录，
    // 夹具必须按测试程序集位置定位，不能依赖进程基础目录。
    private static string Asset(string name)
        => System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(typeof(ParameterDeclarationTests).Assembly.Location)!,
            "ParameterDeclarations", "Assets", name);

    private static CompiledParameterPage CompileBlob()
    {
        var file = ParameterDeclarationParser.ParseFile(Asset("blob-analysis.parameter-tab.xml"));
        var groups = ParameterDeclarationParser.ParseGroupsFile(Asset("shared-groups.xml"));
        var defaults = ParameterDeclarationParser.ParseParameterDefaultsFile(Asset("blob-analysis.parameters.xml"));
        return ParameterDeclarationCompiler.Compile(ParameterGroupLibrary.Expand(file, groups), declaredDefaults: defaults);
    }

    [Fact]
    public void Compiled_declaration_renders_declared_tabs_rows_and_ranges()
    {
        if (System.Windows.Application.Current is null) SunEyeVision.TestShared.WpfTestDispatcher.RequireHiddenDesktop();

        var compiled = CompileBlob();
        // 原厂的极性/上下阈值由 ThresholdType 控制，各筛选区间由 SelectBy* 开关控制
        // （HiddenOperation/VisibleOperation），这里把它们置成"启用"再验证行与区间行的组装。
        var settings = new Dictionary<string, ParameterSetting>(StringComparer.Ordinal)
        {
            ["ThresholdType"] = new ConstantSetting(compiled.DeclaredDefaults["ThresholdType"]),
            // 原厂单选行要求当前值落在声明选项内（NativeIntegerRadioOptions.Validate）。
            ["RoiSelect"] = new ConstantSetting(0L)
        };
        foreach (var port in compiled.Schema.Inputs)
        {
            if (port.Id.StartsWith("SelectBy", StringComparison.Ordinal) && port.Type == TypeRef.ScalarOf(ScalarKind.Boolean))
                settings[port.Id] = new ConstantSetting(true);
        }
        // 声明里的整数单选（原厂 RadioSelecter/RadioSelecter3）由宿主按编译结果提供行选项。
        var radios = compiled.IntegerRadios.ToDictionary(
            pair => pair.Key,
            pair => new NativeIntegerRadioOptions(
                pair.Value.Choices.Select(choice => new NativeIntegerRadioChoice(choice.Value, choice.Label)),
                pair.Value.UseFiveSlotTemplate),
            StringComparer.Ordinal);
        var draft = new FieldSettingsDraft(
            compiled.Schema,
            new FieldSettings(compiled.Schema.Inputs, settings));

        UiRuntime.Run(() =>
        {
            using var view = new DeclaredSettingsView { SelectedPageIndex = 0 };
            view.Bind(draft, new ToolSettingsViewOptions(IntegerRadios: radios));
            var window = new Window { Content = view, Width = 960, Height = 720, ShowInTaskbar = false };
            window.Resources.MergedDictionaries.Add(EditorResources.Shared);
            try
            {
                window.Show();
                window.UpdateLayout();
                UiRuntime.Pump(DispatcherPriority.SystemIdle);

                var headers = UiRuntime.Visuals<TabItem>(view)
                    .Select(tab => tab.Header is SunEyeVision.Plugin.Wpf.Fields.ParamTabHostItem item ? item.NameA : tab.Header as string)
                    .Where(name => name is not null).ToArray();
                Assert.Contains("Tab_Basic Params", headers);
                Assert.Contains("Tab_Run Params", headers);
                Assert.Contains("ResultShow", headers);

                var tabControl = UiRuntime.Visuals<TabControl>(view).First(control => control.Items.Count >= 3);
                var runPageIds = Array.Empty<string>();
                var allIds = new HashSet<string>(StringComparer.Ordinal);
                var rowsById = new Dictionary<string, DeclaredFieldRow>(StringComparer.Ordinal);
                var rangeRows = new List<DeclaredRangeRow>();
                for (var page = 0; page < tabControl.Items.Count; page++)
                {
                    tabControl.SelectedIndex = page;
                    window.UpdateLayout();
                    UiRuntime.Pump(DispatcherPriority.SystemIdle);
                    var rows = UiRuntime.Visuals<DeclaredFieldRow>(view);
                    var ids = rows.Select(row => row.FieldId).ToArray();
                    allIds.UnionWith(ids);
                    foreach (var row in rows) rowsById[row.FieldId] = row;
                    if (page == 1) runPageIds = ids;
                    rangeRows.AddRange(UiRuntime.Visuals<DeclaredRangeRow>(view));
                }

                // 普通行：运行参数页按声明顺序生成，阈值与极性都在。
                Assert.Contains("ThresholdType", runPageIds);
                Assert.Contains("Polarity", runPageIds);
                // 原厂把「更多/专家」放在 Expand 折叠区（AlgorithmTab:546），这些行默认收在高级区，
                // 因此运行参数页的结构行 = 普通行 ∪ 声明为高级的字段。
                var advancedRunIds = compiled.Presentation.Fields
                    .Where(field => field.Layout?.Page == "Tab_Run Params" && field.Layout.Advanced)
                    .Select(field => field.FieldId).ToArray();
                Assert.True(runPageIds.Union(advancedRunIds, StringComparer.Ordinal).Count() >= 20,
                    $"运行参数页只生成了 {runPageIds.Length} 行（高级区 {advancedRunIds.Length} 行）。");

                // 图像源行：候选由宿主注入的引用行，随基本参数页渲染出来。
                Assert.Contains("ImageSource", allIds);

                // 图像源行：候选由宿主注入的引用行，随基本参数页渲染出来。
                Assert.Contains("ImageSource", allIds);

                // 区间行：成对端点在同一个区间行里承载，不是两条独立行。
                Assert.Contains(rangeRows, row => row.ContainsField("MinArea"));
                Assert.Contains(rangeRows, row => row.ContainsField("MaxArea"));
                Assert.True(rangeRows.Count >= 10, $"只生成了 {rangeRows.Count} 个区间行。");

                // 整数单选行（原厂 RadioSelecter）：2 个选项、2 槽模板，点选真实写回设置。
                // 模板命令受 IsLoaded/IsVisible 约束，先切回基本参数页让该行重新可见。
                tabControl.SelectedIndex = 0;
                window.UpdateLayout();
                UiRuntime.Pump(DispatcherPriority.SystemIdle);
                var radioRow = rowsById["RoiSelect"];
                var radio = Assert.IsType<FieldRowModel>(radioRow.Content);
                Assert.Equal("RadioSelecter", radio.TemplateKey);
                Assert.Equal(new object[] { 0, 1 }, radio.EnumEntrysA.Select(entry => entry.ValueA));
                radio.ValueChangedCommand.Execute(radio.EnumEntrysA[1].ValueA);
                Assert.Equal(1L, Assert.IsType<ConstantSetting>(draft.CaptureFields().Read("RoiSelect")).Value);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
