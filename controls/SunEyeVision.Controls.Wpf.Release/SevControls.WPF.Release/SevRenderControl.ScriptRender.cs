using System.Windows;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Controls.Wpf.Release;

/// <summary>
/// 把脚本渲染出口接到本仓 VmRenderControl（原厂 ShellRun 实现 IRender，
/// ShellRun.xaml.cs:284-302/368-371，并在 OnLoad/OnUnload 注册/注销 :415/:471）。
/// 本文件只做契约适配，不改 SevRenderControl 既有渲染语义。
/// </summary>
public partial class SevRenderControl : ISevScriptRenderControl
{
	public FrameworkElement View => this;

	public void Attach()
	{
		SevScriptRenderManager.Instance.SetRenderControl(this);
	}

	public void Detach()
	{
		SevScriptRenderManager.Instance.SetRenderControl(null);
	}

	void ISevScriptRenderControl.SetImage(object image)
	{
		IImageSource = image as SunEyeVision.Controls.RenderInterface.IImageData;
	}

	void ISevScriptRenderControl.ChangeImageComboBoxVisibility(bool flag)
	{
		ChangeImageComboBoxVisibility(flag);
	}

	bool ISevScriptRenderSink.ShowImage(int width, int height, byte[] buffer, string format)
	{
		if (width <= 0 || height <= 0 || buffer == null)
		{
			return false;
		}
		ScriptRenderImageData data = new ScriptRenderImageData(width, height, buffer, format);
		// 原厂 RenderManager 经 IRender.Dispatcher.BeginInvoke 设置 Image；这里保持异步投递。
		Dispatcher.BeginInvoke(new System.Action(() =>
		{
			ImageSource = new ImageData(data.Width, data.Height, data.Buffer, data.PixelFormat);
		}));
		return true;
	}

	bool ISevScriptRenderSink.DrawShape(object shape)
	{
		if (shape == null)
		{
			return false;
		}
		Dispatcher.BeginInvoke(new System.Action(() => DrawShape(shape)));
		return true;
	}
}
