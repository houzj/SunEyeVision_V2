using System.ComponentModel;

namespace SunEyeVision.UI.Features.WorkflowUI.Canvas;

/// <summary>
/// 原厂节点模板（<c>diagramitemtemplate.xaml</c> 的 6 个 <c>ControlTemplate</c>）的绑定源适配层。
///
/// 原厂模板绑的是 <c>VmModuleBaseDecorator</c> 一族的成员；本仓没有该基类（全仓 0 定义），
/// 且不打算为画布视觉再迁一整套节点模型，故用一个只读投影把
/// <see cref="CanvasNodeProjection"/> 暴露成模板认识的成员名。
///
/// 口径：<b>能如实映射的就映射，没建模的如实返回未加载/未启用</b>，不靠猜值让界面"看起来正常"。
/// 每次底层投影的属性变化都整对象通知一次（<c>PropertyChanged(null)</c>），让模板内所有绑定重读。
/// </summary>
public sealed class CanvasNodeVisualAdapter : INotifyPropertyChanged
{
    public CanvasNodeVisualAdapter(CanvasNodeProjection node)
    {
        Node = node ?? throw new System.ArgumentNullException(nameof(node));
        node.PropertyChanged += OnNodeChanged;
    }

    /// <summary>底层节点投影。</summary>
    public CanvasNodeProjection Node { get; }

    // —— 标识与显示 ——
    public string Name => Node.Name;
    public string DispName => Node.DispName;

    /// <summary>原厂节点显示类型（决定节点形状与模板分支），等价于本仓 <c>NodeDisplayType</c>。</summary>
    public string TargetDisplayType => Node.NodeDisplayType;

    /// <summary>模板里同时存在 <c>DisplayType</c> 引用（菜单分支用），与原厂同为节点显示类型。</summary>
    public string DisplayType => Node.NodeDisplayType;

    /// <summary>常态图标路径：本仓工具图标走 <c>ToolIconKey</c>（矢量资源键），没有图片路径模型，如实为空。</summary>
    public string? NormalImagePath => null;

    /// <summary>运行态图标路径：同上，未建模。</summary>
    public string? StateImagePath => null;

    // —— 禁用 / 失败态 ——
    /// <summary>原厂「节点禁用」。本仓对应 <c>IsEnabled=false</c>。</summary>
    public bool IsForbidden => !Node.IsEnabled;

    /// <summary>原厂「分组禁用」，单节点画布下与节点禁用同源。</summary>
    public bool IsModuleForbidden => !Node.IsEnabled;

    /// <summary>原厂「模块加载失败」（米灰底/白图标/文字 0.4）。本仓工具加载失败不进画布，如实为 false。</summary>
    public bool IsLoadFailed => false;

    /// <summary>原厂「模块失败」，同上未建模。</summary>
    public bool IsModuleFailed => false;

    // —— 编辑与选中 ——
    public bool IsReName => Node.IsEditingName;
    public bool IsSelected => Node.IsSelected;
    public bool IsChecked => Node.IsSelected;
    public double Position => Node.X;
    public double Width => Node.VisualWidth;
    public double Height => Node.VisualHeight;

    // —— 画布状态（模板里有引用，但本仓状态挂在画布而非节点上） ——
    /// <summary>工作区锁定：由画布统一判定，节点侧不重复建模。</summary>
    public bool IsLockWorkArea => false;

    /// <summary>参数页展开：由画布/调试窗管理，节点侧不重复建模。</summary>
    public bool IsOpenParams => false;

    /// <summary>单流程模式：多流程未实现，恒为 true。</summary>
    public bool IsSingleProcedure => true;

    /// <summary>远程模式：本机部署，恒为 false。</summary>
    public bool IsRemoteMode => false;

    /// <summary>密码保护：未建模。</summary>
    public bool IsPasswordEnabledA => false;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnNodeChanged(object? sender, PropertyChangedEventArgs args)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));

    /// <summary>解绑（用例与视图退役时调用）。</summary>
    public void Detach() => Node.PropertyChanged -= OnNodeChanged;
}
