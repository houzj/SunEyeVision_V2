using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.Utility.TaskbarSingleInstance;

namespace SunEyeVision.Host;

/// <summary>
/// 等价原厂 <c>SingleInstanceManagerSetup.ArgumentsHandlerInvoker = ApplicationDispatcherInvoker</c>：
/// 参数处理器需要在 WPF 主线程执行（<see cref="App.ProcessCommandLineArgs"/> 激活主窗体并加载方案，
/// 池线程直接调用会跨线程异常）。
/// </summary>
public sealed class ApplicationDispatcherInvoker : IArgumentsHandlerInvoker
{
	public void Invoke(Action<string[]> handlerToInvoke, string[] args)
	{
		Application current = Application.Current;
		if (current?.Dispatcher == null)
		{
			// 主程序尚未建 Dispatcher（理论上不会：管道监听只在主实例启动后有效），退化为同步调用直接暴露问题。
			handlerToInvoke(args);
			return;
		}
		current.Dispatcher.Invoke(() => handlerToInvoke(args), DispatcherPriority.Normal);
	}
}
