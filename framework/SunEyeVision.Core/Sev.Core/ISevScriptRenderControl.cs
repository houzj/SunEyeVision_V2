using System.Windows;

namespace SunEyeVision.Core;

/// <summary>
/// 客户端渲染控件在渲染契约上的等价物（原厂 <c>ShellRun : IRender</c>，
/// <c>ShellRun.xaml.cs:284-302/368-371</c>）。
///
/// 抽离目的：原厂 <c>VmRenderControl</c> 所在程序集（本仓 SunEyeVision.Controls.Wpf.Release）
/// 已引用 XmlUi，XmlUi/参数页不能反向引用它。故把「当作渲染出口的控件」抽成 Core 契约，
/// 参数页只拿契约与 <see cref="View"/>，不碰具体控件类型；这正是原厂 <c>IRender</c> 的接口抽离。
/// </summary>
public interface ISevScriptRenderControl : ISevScriptRenderSink
{
	/// <summary>可放进参数页右栏的 WPF 视图（原厂 ShellRun 自身）。</summary>
	FrameworkElement View { get; }

	/// <summary>注册为当前渲染出口（原厂 <c>RenderManager.Instance.SetRenderControl(this)</c>，ShellRun.xaml.cs:415）。</summary>
	void Attach();

	/// <summary>注销渲染出口（原厂 <c>SetRenderControl(null)</c>，ShellRun.xaml.cs:471）。</summary>
	void Detach();

	/// <summary>原厂 <c>VmRenderControl.IImageSource</c>（ShellRun.xaml:138 绑定 <c>ShellRun.CurImage</c>）。</summary>
	void SetImage(object image);

	/// <summary>原厂 <c>VmRenderControl.ChangeImageComboBoxVisibility</c>（ShellRun.xaml.cs:391）。</summary>
	void ChangeImageComboBoxVisibility(bool flag);
}

/// <summary>
/// 创建客户端渲染控件的工厂。宿主程序集（已引用 Wpf.Release）向 Ioc 注册实现，
/// XmlUi 只按本契约取视图，从而不引入 XmlUi → Wpf.Release 的反向引用。
/// </summary>
public interface ISevScriptRenderViewFactory
{
	/// <summary>创建一个独立的渲染控件；每个参数页实例各持有一个。</summary>
	ISevScriptRenderControl Create();
}
