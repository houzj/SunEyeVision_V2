using SunEyeVision.Core;

namespace SunEyeVision.Controls.Wpf.Release;

/// <summary>
/// 客户端渲染控件工厂（由宿主注册进 Ioc）。XmlUi 的参数页只依赖 Core 契约，
/// 因此不会形成 XmlUi → Wpf.Release 的反向程序集引用。
/// </summary>
public sealed class SevScriptRenderViewFactory : ISevScriptRenderViewFactory
{
	public ISevScriptRenderControl Create()
	{
		return new SevRenderControl();
	}
}
