using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;
using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.DataForUI;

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
        Node = node ?? throw new ArgumentNullException(nameof(node));
        DecorateSource = new CanvasNodeDecorateSource(node);
        node.PropertyChanged += OnNodeChanged;
    }

    /// <summary>底层节点投影。</summary>
    public CanvasNodeProjection Node { get; }

    /// <summary>原厂模板与隐式 Style 经 <c>DecorateSource.*</c> 取编号、名称与运行结果。</summary>
    public CanvasNodeDecorateSource DecorateSource { get; }

    // —— 标识与显示 ——
    /// <summary>
    /// 节点显示名。原厂 <c>HeadReNameTextBox</c> 以 TwoWay 绑到这里，在 <c>IsReName</c> 落回 false 时
    /// <c>UpdateSource()</c> 写回；真正提交（重名校验 + 撤销历史）仍走
    /// <c>WorkflowCanvasControl.Rename.cs</c>，因此这里只暂存到编辑缓冲，不直接改领域实体。
    /// </summary>
    public string Name
    {
        get => Node.DispName;
        set
        {
            if (Node.IsEditingName) Node.RenameBuffer = value;
        }
    }

    public string DispName => Node.DispName;

    /// <summary>
    /// 原厂子显示类型（决定节点形状）。模板里是 <c>DataTrigger Binding="{Binding TargetDisplayType}"
    /// Value="{x:Static local:DiagramItemSubDisplayEnum.IMAGE}"</c>，用枚举比较，所以这里必须给枚举，
    /// 给字符串会导致触发器永不命中。
    /// </summary>
    public DiagramItemSubDisplayEnum TargetDisplayType => ParseEnum<DiagramItemSubDisplayEnum>(Node.NodeDisplayType);

    /// <summary>
    /// 原厂节点显示类型。隐式 Style 用 <c>{x:Static DataForUI:ModuleDisplayType.FUNCTION}</c> 比较，
    /// 所以类型必须是 <see cref="ModuleDisplayType"/>；注册成字符串会在布局期抛
    /// "'FUNCTION' 不是属性 'DisplayType' 的有效值"。
    ///
    /// 未声明 / 解析失败一律按 <b>NORMAL</b>：原厂读取模块 <c>ToolItemInfo.xml</c> 时，
    /// 空值、解析失败、文件不存在三种情况都落到 <c>NORMAL</c>（<c>VmModuleBaseDecorator.cs:125-141</c>），
    /// <c>DEFAULT</c> 只是异常路径的兜底（<c>:148</c>）。
    /// 我方工具目录多数声明为 <c>"DEFAULT"</c>，直接透传会进不了 Style 的 <c>MODULE</c> 分支——
    /// 表现为右键菜单不挂（回落到画布空白菜单）、禁用/失败/运行态触发器全部不生效。
    /// </summary>
    public ModuleDisplayType DisplayType => ParseModuleDisplayType(Node.NodeDisplayType);

    private static ModuleDisplayType ParseModuleDisplayType(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return ModuleDisplayType.NORMAL;
        return Enum.TryParse<ModuleDisplayType>(name, ignoreCase: true, out var value)
            && value != ModuleDisplayType.DEFAULT
            ? value
            : ModuleDisplayType.NORMAL;
    }

    /// <summary>目录里的显示类型是字符串，按枚举名解析；未声明/未知一律 DEFAULT（原厂默认卡片）。</summary>
    private static T ParseEnum<T>(string? name) where T : struct, Enum
        => Enum.TryParse<T>(name, ignoreCase: true, out var value) ? value : default;

    /// <summary>
    /// 常态图标。与原厂 <c>VmModuleDecorator.NormalImagePath</c> 同构
    /// （<c>decompiled/WpfControls/VMControls.WPF.DataForUI/VmModuleDecorator.cs:89-103</c>）：
    /// 原厂取 <c>模块目录\&lt;模块名&gt;_NormalLogo.png</c>，本仓把 62 张原厂 20×20 图标按 ToolId 存入
    /// <c>Resources/Toolbox/Nodes/&lt;ToolId&gt;_NormalLogo.png</c>，路径规则一致。
    /// </summary>
    public string? NormalImagePath => NodeIconPath("_NormalLogo.png");

    /// <summary>状态态图标（白色版），同原厂 <c>_StateLogo.png</c>（同文件 :108-122）。</summary>
    public string? StateImagePath => NodeIconPath("_StateLogo.png");

    private string? NodeIconPath(string suffix)
        => string.IsNullOrWhiteSpace(Node.ToolType)
            ? null
            : $"pack://application:,,,/SunEyeVision.UI;component/Resources/Toolbox/Nodes/{Node.ToolType}{suffix}";

    // —— 禁用 / 失败态 ——
    /// <summary>原厂「节点禁用」。本仓对应 <c>IsEnabled=false</c>。</summary>
    public bool IsForbidden => !Node.IsEnabled;

    /// <summary>原厂「分组禁用」，单节点画布下与节点禁用同源。</summary>
    public bool IsModuleForbidden => !Node.IsEnabled;

    /// <summary>原厂「模块加载失败」（米灰底/白图标/文字 0.4）。本仓工具加载失败不进画布，如实为 false。</summary>
    public bool IsLoadFailed => false;

    /// <summary>原厂「模块失败」，同上未建模。</summary>
    public bool IsModuleFailed => false;

    /// <summary>原厂「参数配置完整」。模板据此点亮虚线框并换灰底；本仓判据是必需输入是否已配置。</summary>
    public bool IsModuleConfigCorrect => !Node.HasUnconfiguredRequiredInputs;

    /// <summary>运行结果三值（未运行 null / 通过 true / 失败 false），与原厂 <c>DecorateSource.IsRunOK</c> 同义。</summary>
    public bool? RunState => Node.RunState switch
    {
        CanvasNodeRunState.Passed => true,
        CanvasNodeRunState.Rejected or CanvasNodeRunState.Failed => false,
        _ => null
    };

    // —— 编辑与选中 ——
    public bool IsReName
    {
        get => Node.IsEditingName;
        set => Node.IsEditingName = value;
    }

    public bool IsSelected => Node.IsSelected;
    public bool IsChecked => Node.IsSelected;

    /// <summary>原厂模板的 <c>Position</c> 是 <see cref="Point"/>（画布坐标），不是单轴偏移。</summary>
    public Point Position => new(Node.X, Node.Y);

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

    /// <summary>
    /// 原厂 <c>IsSupportCopyParam</c> 实际语义是"<b>不支持</b>复制参数"
    /// （<c>VmModuleDecorator.cs:178</c> 直接返回 <c>IsUnsupportCopyParams()</c>），
    /// 模板条件 <c>IsSupportCopyParam=False</c> 才启用「复制参数」（<c>diagramitemtemplate.xaml:851-858</c>）。
    /// 本仓工具都支持参数复制，故恒 false。
    /// </summary>
    public bool IsSupportCopyParam => false;

    /// <summary>「断开连接」子菜单的数据源（原厂 <c>DisLinkTo</c>）。</summary>
    public IReadOnlyList<CanvasNodeLinkSource> DisLinkTo => Node.DisLinkTo;

    /// <summary>画布注入的节点操作实现；未注入时所有菜单命令为 null（菜单项随之禁用，不伪造可用状态）。</summary>
    public ICanvasNodeCommands? Commands
    {
        get => _commands;
        set
        {
            if (ReferenceEquals(_commands, value)) return;
            _commands = value;
            // 菜单项的命令是惰性创建的，注入后必须通知一次，否则已经求值过的绑定会一直拿到 null。
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
    }

    private ICanvasNodeCommands? _commands;

    // —— 原厂菜单命令（diagramitemtemplate.xaml:801-925 逐项绑定） ——

    /// <summary>「删除」。</summary>
    public ICommand? DeleteItemCommand =>
        Commands is null ? null : _deleteItem ??= new NodeCommand(() => Commands.DeleteNode(Node));

    /// <summary>「复制」。</summary>
    public ICommand? CopyItemCommand =>
        Commands is null ? null : _copyItem ??= new NodeCommand(() => Commands.CopyNode(Node));

    /// <summary>「复制参数」。</summary>
    public ICommand? CopyAlgoParamItemCommand =>
        Commands is null ? null : _copyParameters ??= new NodeCommand(() => Commands.CopyNodeParameters(Node));

    /// <summary>「粘贴参数」。</summary>
    public ICommand? PasteAlgoParamItemCommand =>
        Commands is null ? null : _pasteParameters ??= new NodeCommand(() => Commands.PasteNodeParameters(Node));

    /// <summary>「重命名」。</summary>
    public ICommand? RenameCommand =>
        Commands is null ? null : _rename ??= new NodeCommand(() => Commands.RenameNode(Node));

    /// <summary>「禁用」。</summary>
    public ICommand? ForbiddenItemCommand =>
        Commands is null ? null : _forbid ??= new NodeCommand(() => Commands.SetNodeEnabled(Node, false));

    /// <summary>「启用」。</summary>
    public ICommand? ActivateItemCommand =>
        Commands is null ? null : _activate ??= new NodeCommand(() => Commands.SetNodeEnabled(Node, true));

    /// <summary>「断开连接」子菜单项的命令，参数是该子项（<see cref="CanvasNodeLinkSource"/>）。</summary>
    public ICommand? DeleteConnectionCommand =>
        Commands is null ? null : _disconnect ??= new NodeParameterCommand(parameter =>
        {
            if (parameter is CanvasNodeLinkSource source) Commands.DisconnectLink(Node, source.Connection);
        });

    private NodeCommand? _deleteItem, _copyItem, _copyParameters, _pasteParameters, _rename, _forbid, _activate;
    private NodeParameterCommand? _disconnect;

    /// <summary>极简命令包装：只转发执行，不参与可执行判定（原厂菜单的启用条件是绑在数据上的）。</summary>
    private sealed class NodeCommand(Action execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
    }

    /// <summary>带参数的命令包装：「断开连接」子菜单项会把自身作为参数传入。</summary>
    private sealed class NodeParameterCommand(Action<object?> execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute(parameter);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnNodeChanged(object? sender, PropertyChangedEventArgs args)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));

    /// <summary>解绑（用例与视图退役时调用）。</summary>
    public void Detach() => Node.PropertyChanged -= OnNodeChanged;
}

/// <summary>
/// 原厂模板的 <c>DecorateSource</c> 等价物：模板只用它取节点编号、名称与运行结果
/// （<c>diagramitemtemplate.xaml:1119,1141,1762,1770</c>）。
/// 其余成员（<c>ExecuteCount</c>/<c>ProcessTime</c>/<c>IsEnableLoop</c> 等）属运行装饰，本仓未建模，不伪造。
/// </summary>
public sealed class CanvasNodeDecorateSource
{
    public CanvasNodeDecorateSource(CanvasNodeProjection node)
        => Node = node ?? throw new ArgumentNullException(nameof(node));

    public CanvasNodeProjection Node { get; }

    /// <summary>节点编号（原厂模板左列显示）。</summary>
    public string ID => Node.GlobalIndex.ToString(CultureInfo.InvariantCulture);

    public string Name => Node.DispName;

    /// <summary>参数是否就绪。</summary>
    public bool IsReady => !Node.HasUnconfiguredRequiredInputs;

    /// <summary>运行结果三值。</summary>
    public bool? IsRunOK => Node.RunState switch
    {
        CanvasNodeRunState.Passed => true,
        CanvasNodeRunState.Rejected or CanvasNodeRunState.Failed => false,
        _ => null
    };
}
