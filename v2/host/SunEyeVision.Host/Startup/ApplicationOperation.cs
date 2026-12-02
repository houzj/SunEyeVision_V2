using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using SunEyeVision.Log;
using SunEyeVision.Core;
using SunEyeVision.Identity;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.WatchDog;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Host;

public class ApplicationOperation : IApplicationOperation
{
	public void RegisterMainWindow(Window win)
	{
		System.Windows.Application.Current.MainWindow = win;
		App.AddMainWindowClosingHandle();
	}

	public void ReplaceMainWindow(Window newWindow)
	{
		App.RemoveMainWindowClosingHandle();
		System.Windows.Application.Current.MainWindow = newWindow;
		App.AddMainWindowClosingHandle();
	}

	public void UnRegisterMainWindow(Window win)
	{
		App.RemoveMainWindowClosingHandle();
		System.Windows.Application.Current.MainWindow = null;
	}

	public void Dispose()
	{
		Program.MainData.DoClose();
		WatchDogService.Instance.Dispose();
		ServerSDKManager.serverSDKManager.mSolutionManager.ShieldModuleCbResult();
		bool isDispose = false;
		string config = ConfigurationHelper.GetConfig("IsRunBackground");
		bool isRunBackground = config == "1";
		if (!isRunBackground)
		{
			Program.MainData.IsShowProgressMask = true;
			Program.MainData.MaskMessage = "正在关闭方案";
		}
		RunSyncWithEvent(() =>
		{
			LogHelper.Info("SDK destroy handle start.");
			SevSolution.Instance.Dispose(isRunBackground);
			isDispose = true;
			LogHelper.Info("SDK destroy handle end.");
		});
		LogHelper.Info("ComPatibleTool destroy start");
		// 只终止本产品安装目录内的兼容工具进程。原件的 CompatibleTool 同名进程属于原厂安装，
		// 直接按进程名终止会杀掉同机上运行的原厂软件，因此这里按可执行路径判定归属。
		int killedCount = PlatformIdentity.KillOwnProcesses(PlatformIdentity.CompatibleToolProcessName, 10000);
		LogHelper.Info($"ComPatibleTool destroy end, killed={killedCount}");
	}

	private void RunSyncWithEvent(Action function)
	{
		bool threadEnd = false;
		object syncObj = new object();
		Task.Run(() =>
		{
			lock (syncObj)
			{
				function();
				threadEnd = true;
			}
		});
		while (true)
		{
			lock (syncObj)
			{
				if (threadEnd)
				{
					break;
				}
				System.Windows.Forms.Application.DoEvents();
				Thread.Sleep(1);
			}
		}
	}
}
