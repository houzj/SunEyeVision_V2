using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Wpf.Adapters.Fields;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation;
using SunEyeVision.TestShared;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 原厂参数页宿主（<see cref="ParamsTabUserControl"/>）承接本方参数行的试点：
/// 桥接模型给出 <c>TabsA</c>，宿主按页签渲染，行由 <c>ParamListView</c> 按 <c>GroupName</c> 分组后
/// 交给 <c>ParamUserControl</c> 按 <c>DisplayType</c> 取模板——这条链路一旦通，
/// 页签装配就可以从程序化 <c>TabControl</c> 切到原厂宿主。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ParamTabHostRenderTests
{
    [Fact]
    public void Original_host_renders_our_rows_by_tab_and_group() => WpfTestDispatcher.Invoke(() =>
    {
        var groupA = new NativeParameterGroup("基本参数");
        var groupB = new NativeParameterGroup("结果显示");
        using var row1 = new NativeParameterRow(groupA, new TextBlock { Text = "row1" });
        using var row2 = new NativeParameterRow(groupA, new TextBlock { Text = "row2" });
        using var row3 = new NativeParameterRow(groupB, new TextBlock { Text = "row3" });

        var model = new ParamTabHostModel();
        model.TabsA.Add(new ParamTabHostItem
        {
            NameA = "基本参数",
            Collection = new List<NativeParameterRow> { row1, row2 }
        });
        model.TabsA.Add(new ParamTabHostItem
        {
            NameA = "结果显示",
            Collection = new List<NativeParameterRow> { row3 }
        });

        var host = new ParamsTabUserControl { DataContext = model };
        var window = new Window { Content = host, Width = 480, Height = 360, ShowInTaskbar = false };
        try
        {
            window.Show();
            window.UpdateLayout();
            UiRuntime.Pump();

            var texts = UiRuntime.Visuals<TextBlock>(host).Select(block => block.Text).Where(text => !string.IsNullOrEmpty(text)).ToArray();
            Assert.Contains("基本参数", texts);
            Assert.Contains("row1", texts);

            Assert.Equal(2, UiRuntime.Visuals<ParamUserControl>(host).Count());

            model.TabIndex = 1;
            window.UpdateLayout();
            UiRuntime.Pump();

            Assert.Single(UiRuntime.Visuals<ParamUserControl>(host));
            Assert.Contains("row3", UiRuntime.Visuals<TextBlock>(host).Select(block => block.Text));
        }
        finally
        {
            window.Close();
        }
    });
}
