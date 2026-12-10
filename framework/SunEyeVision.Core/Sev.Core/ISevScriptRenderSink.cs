using System;

namespace SunEyeVision.Core;

/// <summary>
/// 脚本 <c>ShowImage</c> / <c>DrawShape</c> 的渲染出口（最小跨进程契约）。
///
/// 原厂取证（2026-12-09，反编译树 .testdata/decomp-script、.tmp/t114-decomp）：
/// - 脚本侧入口：<c>Script.Methods.ScriptMethods.ShowImage / DrawShape</c>
///   （<c>Script.Methods.decompiled.cs:1492-1510</c>）；
/// - 转发目标：<c>Script.Render.RenderManager.Instance</c>（<c>Script.Render/RenderManager.cs:18-63</c>），
///   它持有参数页控件 <c>IRender</c>（<c>IRender.cs:5-13</c>），由参数页在 <c>Loaded</c> 时注册、
///   <c>Unloaded</c> 时注销（<c>ShellRun.xaml.cs:415/471</c>）；
/// - 原厂脚本与参数页同进程，所以 <c>RenderManager</c> 能直接 <c>Dispatcher.BeginInvoke</c> 到 UI 线程。
///
/// 本侧脚本在服务端进程执行，参数页在主程序进程，没有同进程 <c>IRender</c> 可拿。
/// 该接口就是替代 <c>IRender</c> 的最小跨进程出口：
/// - 谁注册：客户端参数页的渲染控件（<c>SevRenderControl</c>）在 Loaded 时经
///   <c>SevScriptRenderManager.SetRenderControl</c> 注册，Unloaded 时注销；
/// - 传什么：ShowImage 传宽、高、像素缓冲、格式（<c>Gray8</c>/<c>Rgb24</c>）；
///   DrawShape 传 <c>SunEyeVision.Data.ShapeDefine</c> 形状对象（与原厂 <c>IRender.DrawShape(object)</c> 同一载荷）；
/// - 客户端谁消费：主程序进程的参数页右栏渲染控件（原厂 <c>ShellRun</c> 的 <c>VmRenderControl</c>，
///   <c>ShellRun.xaml:138</c>）；
/// - 失败怎么传播：返回 <c>false</c> 表示未送达（参数非法 / 客户端无订阅者 / 通道不可用），
///   方法不得在无法显示时返回 <c>true</c>；未注册实现的进程由调用方显式抛 <see cref="NotSupportedException"/>。
/// </summary>
public interface ISevScriptRenderSink
{
	/// <summary>
	/// 显示图像（原厂 <c>IRender.Image</c> setter，<c>ShellRun.xaml.cs:286-302</c>）。
	/// 返回 <c>false</c> 表示未送达；不得在未显示时返回 <c>true</c>。
	/// </summary>
	bool ShowImage(int width, int height, byte[] buffer, string format);

	/// <summary>
	/// 绘制图形（原厂 <c>IRender.DrawShape(object)</c>，<c>IRender.cs:11</c>）。
	/// <paramref name="shape"/> 为 <c>SunEyeVision.Data.ShapeDefine</c> 形状对象；返回 false 表示未送达。
	/// </summary>
	bool DrawShape(object shape);
}
