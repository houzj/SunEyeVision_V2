using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.DataForUI;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;

/// <summary>
/// 节点宿主：承接原厂 <c>diagramitemtemplate.xaml</c> 里 <c>TargetType=DiagramItem</c> 的 6 个
/// <c>ControlTemplate</c>。
///
/// 为什么不直接转正原厂 <c>DiagramItem</c>：它继承 <c>ServiceProvideControl</c>，
/// 而后者依赖原厂 <c>WindowUtilities.Service.AdornerLayer</c>（本机无该程序集、无反编译源），
/// 且另一条链要 <c>VmModuleBaseDecorator</c>（全仓 0 定义）。本类只保留模板真正读到的
/// 12 个依赖属性，结点数据由 <c>CanvasNodeVisualAdapter</c> 经默认 Style 的 Setter 搬进来。
///
/// 属性名与原件一致（<c>DisplayType</c>/<c>RunState</c>/<c>IsModuleForbidden</c>…），
/// 以免模板内的 <c>TemplateBinding</c> 与 <c>RelativeSource AncestorType</c> 需要再改写。
/// </summary>
public class DiagramNodeHost : ContentControl
{
    /// <summary>
    /// 节点显示类型（原件同名附加属性的等价物）。
    /// 类型必须是原厂 <see cref="ModuleDisplayType"/>：隐式 Style 与模板的 Trigger 用
    /// <c>{x:Static DataForUI:ModuleDisplayType.FUNCTION}</c> 这类枚举值比较；注册成 <c>string</c> 会在
    /// 布局期抛 "'FUNCTION' 不是属性 'DisplayType' 的有效值"。
    /// </summary>
    public static readonly DependencyProperty DisplayTypeProperty = DependencyProperty.Register(
        nameof(DisplayType), typeof(ModuleDisplayType), typeof(DiagramNodeHost), new PropertyMetadata(ModuleDisplayType.DEFAULT));

    /// <summary>端口/整块命中态。</summary>
    public static readonly DependencyProperty IsHitedProperty = DependencyProperty.Register(
        nameof(IsHited), typeof(bool), typeof(DiagramNodeHost), new PropertyMetadata(false));

    /// <summary>工作区锁定（原件由 <c>ItemsPage</c> 下压，本类留默认值由上层注入）。</summary>
    public static readonly DependencyProperty IsLockWorkAreaProperty = DependencyProperty.Register(
        nameof(IsLockWorkArea), typeof(bool), typeof(DiagramNodeHost), new PropertyMetadata(false));

    /// <summary>参数页展开（同上）。</summary>
    public static readonly DependencyProperty IsOpenParamsProperty = DependencyProperty.Register(
        nameof(IsOpenParams), typeof(bool), typeof(DiagramNodeHost), new PropertyMetadata(false));

    /// <summary>模块参数是否就绪（原件绑 <c>DecorateSource.IsReady</c>）。</summary>
    public static readonly DependencyProperty IsModuleConfigCorrectProperty = DependencyProperty.Register(
        nameof(IsModuleConfigCorrect), typeof(bool), typeof(DiagramNodeHost), new PropertyMetadata(false));

    /// <summary>模块失败态。</summary>
    public static readonly DependencyProperty IsModuleFailedProperty = DependencyProperty.Register(
        nameof(IsModuleFailed), typeof(bool), typeof(DiagramNodeHost), new PropertyMetadata(false));

    /// <summary>模块禁用态。</summary>
    public static readonly DependencyProperty IsModuleForbiddenProperty = DependencyProperty.Register(
        nameof(IsModuleForbidden), typeof(bool), typeof(DiagramNodeHost), new PropertyMetadata(false));

    /// <summary>运行态：原件用三值（未运行 null / 通过 true / 失败 false）。</summary>
    public static readonly DependencyProperty RunStateProperty = DependencyProperty.Register(
        nameof(RunState), typeof(bool?), typeof(DiagramNodeHost), new PropertyMetadata(null));

    /// <summary>
    /// 名称最大长度。原件是<b>静态常量</b>（模板写作 <c>MaxLength="{x:Static local:DiagramItem.MaxNameLenth}"</c>），
    /// 不是依赖属性；取值与本仓改名规则一致（1–64 字符）。
    /// </summary>
    public const int MaxNameLenth = 64;

    /// <summary>下一个可连接节点集合（原件取 <c>IVmModule</c> 附加属性）。</summary>
    public static readonly DependencyProperty NextItemsSourceProperty = DependencyProperty.Register(
        nameof(NextItemsSource), typeof(IEnumerable), typeof(DiagramNodeHost), new PropertyMetadata(null));

    /// <summary>节点位置（原件用于摆放与菜单判定）。</summary>
    public static readonly DependencyProperty PositionProperty = DependencyProperty.Register(
        nameof(Position), typeof(Point), typeof(DiagramNodeHost), new PropertyMetadata(default(Point)));

    /// <summary>删除命令（模板内的节点菜单按钮绑定）。</summary>
    public static readonly DependencyProperty DeleteCommandProperty = DependencyProperty.Register(
        nameof(DeleteCommand), typeof(ICommand), typeof(DiagramNodeHost), new PropertyMetadata(null));

    /// <summary>打开流程命令（原件取 <c>ProcedureConfigControl.OpenProcedureCommand</c>）。</summary>
    public static readonly DependencyProperty OpenProcedureCommandProperty = DependencyProperty.Register(
        nameof(OpenProcedureCommand), typeof(ICommand), typeof(DiagramNodeHost), new PropertyMetadata(null));

    public ModuleDisplayType DisplayType { get => (ModuleDisplayType)GetValue(DisplayTypeProperty); set => SetValue(DisplayTypeProperty, value); }
    public bool IsHited { get => (bool)GetValue(IsHitedProperty); set => SetValue(IsHitedProperty, value); }
    public bool IsLockWorkArea { get => (bool)GetValue(IsLockWorkAreaProperty); set => SetValue(IsLockWorkAreaProperty, value); }
    public bool IsOpenParams { get => (bool)GetValue(IsOpenParamsProperty); set => SetValue(IsOpenParamsProperty, value); }
    public bool IsModuleConfigCorrect { get => (bool)GetValue(IsModuleConfigCorrectProperty); set => SetValue(IsModuleConfigCorrectProperty, value); }
    public bool IsModuleFailed { get => (bool)GetValue(IsModuleFailedProperty); set => SetValue(IsModuleFailedProperty, value); }
    public bool IsModuleForbidden { get => (bool)GetValue(IsModuleForbiddenProperty); set => SetValue(IsModuleForbiddenProperty, value); }
    public bool? RunState { get => (bool?)GetValue(RunStateProperty); set => SetValue(RunStateProperty, value); }
    public IEnumerable? NextItemsSource { get => (IEnumerable?)GetValue(NextItemsSourceProperty); set => SetValue(NextItemsSourceProperty, value); }
    public Point Position { get => (Point)GetValue(PositionProperty); set => SetValue(PositionProperty, value); }
    public ICommand? DeleteCommand { get => (ICommand?)GetValue(DeleteCommandProperty); set => SetValue(DeleteCommandProperty, value); }
    public ICommand? OpenProcedureCommand { get => (ICommand?)GetValue(OpenProcedureCommandProperty); set => SetValue(OpenProcedureCommandProperty, value); }
}
