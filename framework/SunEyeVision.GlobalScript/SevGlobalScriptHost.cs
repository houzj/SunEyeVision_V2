using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.GlobalScript;

/// <summary>
/// 全局脚本宿主门面（供平台 SDK seam 调用）。
///
/// 原厂 <c>IMVS_*4GlobalScript</c> 各入口由原生层转成 <c>CMDStatusWithServer</c> 命令发给脚本进程；
/// 本产品脚本与平台同进程，这里直接把同一批命令交给 <see cref="Support.GlobalManager"/>，
/// 命令编号、命令语义与执行顺序都与原厂一致，不另立一套脚本控制协议。
/// </summary>
public static class SevGlobalScriptHost
{
	private static readonly object SyncRoot = new object();

	private static bool _started;

	/// <summary>启动脚本引擎（原厂 IMVS_StartGlobalScript，单进程对应 StartByDll）。</summary>
	public static int Start(IntPtr sdkHandle)
	{
		lock (SyncRoot)
		{
			if (_started)
			{
				return 0;
			}
			int result = Support.GlobalManager.GetInstance().StartByDll(sdkHandle);
			_started = result == 0;
			return result;
		}
	}

	/// <summary>打开脚本界面（原厂 IMVS_OpenGlobalScriptInteface，对应 ShowWindow）。</summary>
	public static int OpenInterface()
	{
		return Handle(Support.CMDStatusWithServer.ShowWindow);
	}

	/// <summary>脚本执行一次（原厂 IMVS_ExecuteOnce4GlobalScript）。</summary>
	public static int RunOnce()
	{
		return Handle(Support.CMDStatusWithServer.ExcuteOnce);
	}

	/// <summary>脚本连续执行（原厂 IMVS_ContinousRunStart4GlobalScript）。</summary>
	public static int StartContinuous()
	{
		return Handle(Support.CMDStatusWithServer.ExcuteContinue);
	}

	/// <summary>停止脚本（原厂 IMVS_StopExecute4GlobalScript）。</summary>
	public static int Stop()
	{
		return Handle(Support.CMDStatusWithServer.StopExcute);
	}

	/// <summary>下发脚本参数（原厂 IMVS_SetParamValue4GlobalScript，对应 SetMsgFromUI）。</summary>
	public static int SetParams(string data)
	{
		string reply = string.Empty;
		return HandleText(Support.CMDStatusWithServer.SetMsgFromUI, data, ref reply);
	}

	/// <summary>读取脚本参数（原厂 IMVS_GetParamValue4GlobalScript，对应 GetMsgToUI）。</summary>
	public static int GetParams(string request, out string response)
	{
		string reply = string.Empty;
		int result = HandleText(Support.CMDStatusWithServer.GetMsgToUI, request, ref reply);
		response = reply;
		return result;
	}

	/// <summary>脚本随方案加载（原厂 LoadSolution 命令）。</summary>
	public static int LoadSolution(string filePath)
	{
		string reply = string.Empty;
		return HandleText(Support.CMDStatusWithServer.LoadSolution, filePath, ref reply);
	}

	/// <summary>脚本随方案保存（原厂 SaveSolution 命令），返回保存路径。</summary>
	public static int SaveSolution(out string filePath)
	{
		string reply = string.Empty;
		int result = Handle(Support.CMDStatusWithServer.SaveSolution, ref reply);
		filePath = reply;
		return result;
	}

	/// <summary>命令执行前确保脚本引擎已启动（原厂脚本进程常驻，本产品按需启动）。</summary>
	private static int EnsureStarted()
	{
		if (_started)
		{
			return 0;
		}
		return Start(SunEyeVision.PlatformSDKCS.CSevObjectBase.mhandle);
	}

	private static int Handle(Support.CMDStatusWithServer command, ref string reply)
	{
		int started = EnsureStarted();
		if (started != 0)
		{
			return started;
		}
		return Support.GlobalManager.GetInstance().HandleCmd((int)command, IntPtr.Zero, 0, ref reply);
	}

	private static int Handle(Support.CMDStatusWithServer command)
	{
		string reply = string.Empty;
		return Handle(command, ref reply);
	}

	private static int HandleText(Support.CMDStatusWithServer command, string text, ref string reply)
	{
		int started = EnsureStarted();
		if (started != 0)
		{
			return started;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
		if (bytes.Length == 0)
		{
			return Handle(command, ref reply);
		}
		IntPtr buffer = Marshal.AllocHGlobal(bytes.Length);
		try
		{
			Marshal.Copy(bytes, 0, buffer, bytes.Length);
			return Support.GlobalManager.GetInstance().HandleCmd((int)command, buffer, bytes.Length, ref reply);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}
}
