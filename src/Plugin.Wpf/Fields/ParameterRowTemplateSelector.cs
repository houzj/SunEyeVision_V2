using System;
using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Plugin.Wpf.Fields;

/// <summary>
/// 按 <see cref="FieldRowModel"/> 解析出的模板键选取原参数行 DataTemplate。
///
/// 对齐原厂 <c>ParamUserControl</c> 的 ContentTemplateSelector 语义：键来自
/// <see cref="DeclaredFieldTemplateRegistry.ResolveTemplateKey"/>，在宿主资源树中查找；
/// 找不到直接抛错（不允许静默渲染成空行）。
/// </summary>
public sealed class ParameterRowTemplateSelector : DataTemplateSelector
{
    public static ParameterRowTemplateSelector Instance { get; } = new();

    public override DataTemplate? SelectTemplate(object item, DependencyObject container)
    {
        // WPF 契约：选择器返回 null 表示“用默认模板”。
        // ContentPresenter 在内容复用/模板重建时会对任意内容做探测性调用，
        // 这里抛异常会直接把模板应用打断（实测表现为单选组模板内的内容
        // 命中本选择器后整页崩溃）。原厂 MyDataTemplateSelector 同样 return null 兜底。
        // 真正的声明错误仍由下面「模板键不存在」分支暴露，不因此放宽。
        if (item is not FieldRowModel model)
            return null;

        var host = (FrameworkElement)container;
        // 原厂查找顺序：宿主（平台）资源优先，其次才是合并进来的工具字典。
        var template = host.TryFindResource(model.TemplateKey) as DataTemplate
            ?? ParameterTemplateResources.Find(model.TemplateKey)
            ?? throw new InvalidOperationException(
                $"未声明的原参数行模板：{model.TemplateKey}（字段 {model.FieldId}）" +
                "；工具自定义模板需按约定路径贡献 DataTemplate/ParamUserControlDataTemplate.xaml，或显式登记。");
        return template;
    }
}
