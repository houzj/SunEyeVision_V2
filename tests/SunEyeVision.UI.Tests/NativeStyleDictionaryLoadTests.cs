using System;
using System.Linq;
using System.Windows;
using SunEyeVision.TestShared;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 迁移件依赖的样式字典必须真能被加载：合并项一旦指向未转正的 <c>.pending</c> 文件，
/// 编译期不会报错，只有运行到那一刻才抛 <see cref="System.IO.IOException"/>。
/// 本用例把「已转正控件实际引用的字典」逐个实加载一次，锁住这条潜伏路径。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class NativeStyleDictionaryLoadTests
{
    private const string Prefix = "/SunEyeVision.Plugin.Wpf;component/Themes/Native/Composition/";

    /// <summary>PasswordTextBox / SectorCaliperStack / roiselectdatatemplate 三条消费链用到的全部合并字典。</summary>
    public static TheoryData<string> MergedDictionaries() => new()
    {
        Prefix + "SharedStyles/ComboBoxStyle/ListViewComboBoxStyle.xaml",
        Prefix + "SharedStyles/ButtonStyle/BottomButtonStyle.xaml",
        Prefix + "SharedStyles/ButtonStyle/NormalButtonStyle.xaml",
        Prefix + "SharedStyles/ScrollBarStyle/RecScrollBarStyle.xaml",
        Prefix + "SharedStyles/RadioButtonStyle/RadioButtonStyle.xaml",
        Prefix + "SharedStyles/ButtonStyle/ToggleButtonStyle.xaml",
        Prefix + "SharedStyles/TextBlockStyle/TextBlockStyle.xaml",
        Prefix + "SharedStyles/TextBoxStyle/TextBoxStyle.xaml",
        Prefix + "SharedStyles/ItemsControlStyle/ItemsControlStyle.xaml",
    };

    [Theory]
    [MemberData(nameof(MergedDictionaries))]
    public void Merged_dictionary_can_be_loaded(string source) => WpfTestDispatcher.Invoke(() =>
    {
        var dictionary = new ResourceDictionary { Source = new Uri(source, UriKind.Relative) };
        Assert.NotEmpty(dictionary.Keys.Cast<object>());
    });

    [Fact]
    public void Roi_select_template_inflates_with_all_of_its_merges() => WpfTestDispatcher.Invoke(() =>
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri(Prefix + "ParameterPresentation/paramtabcontrol/listview/roiselectdatatemplate.xaml", UriKind.Relative)
        };

        Assert.NotEmpty(dictionary.Keys.Cast<object>());
        Assert.NotEmpty(dictionary.MergedDictionaries);
    });

    /// <summary>
    /// 原厂参数页组的两个容器（页签内容 + 页面板）必须能实例化：
    /// 它们内部按 <c>TabTypeEnum</c> 切列表/面板两种模板，任一资源或类型缺失都会在装载时抛错。
    /// </summary>
    [Fact]
    public void Native_parameter_page_containers_can_be_instantiated() => WpfTestDispatcher.Invoke(() =>
    {
        var page = new SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamsTabUserControl();
        var panel = new SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTabPanel.ParamsTabControlPanal();

        Assert.IsAssignableFrom<FrameworkElement>(page);
        Assert.IsAssignableFrom<FrameworkElement>(panel);
        Assert.NotNull(page.Template);
        Assert.NotNull(panel.Content);
    });

    /// <summary>
    /// 原厂节点模板必须能整体加载，并能按形状键取到节点外观模板。
    /// 模板内若有未定义键或指向不存在类型的触发器，编译期不报错、加载即抛。
    /// </summary>
    [Fact]
    public void Native_node_template_loads_and_exposes_shape_templates() => WpfTestDispatcher.Invoke(() =>
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri("/SunEyeVision.Plugin.Wpf;component/Themes/Native/Input/WorkspaceControls/base/diagramitemtemplate.xaml", UriKind.Relative)
        };

        Assert.NotEmpty(dictionary.Keys.Cast<object>());
        foreach (var shape in new[] { "NORMAL", "Square", "GROUP", "PROCESS", "NONE" })
        {
            Assert.NotNull(dictionary[shape]);
        }
    });
}
