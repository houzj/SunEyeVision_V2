using System;
using System.Collections.Generic;
using System.Text;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 平台宿主 seam 的托管实现（进程内）。
///
/// 原厂 <c>iMVS-6000PlatformSDK.dll</c> 是平台宿主的原生实现，负责句柄、流程/模块注册、
/// 接管状态与回调；本产品不链接该原生库，改为在本程序集内提供等价能力。
/// 当前只落地启动链所需的最小面：句柄、流程注册、接管状态、平台信息、全局脚本触发。
/// 后续接入独立 Server 进程时，只替换本类内部实现，上层 <see cref="NativeMethods"/> 签名不变。
/// </summary>
internal static class SevPlatformHost
{
	internal const int Ok = 0;

	/// <summary>原厂语义：平台未连接，调用方可重试（SevSolution.GetSolutionTakeState 会容忍该码）。</summary>
	internal const int NotConnected = -536870899;

	private static readonly object SyncRoot = new object();

	private static readonly Dictionary<uint, string> Processes = new Dictionary<uint, string>();

	private static uint _nextProcessId = 1;

	private static uint _nextModuleId = 1;

	private static IntPtr _handle = IntPtr.Zero;

	internal static IntPtr Handle
	{
		get
		{
			lock (SyncRoot)
			{
				return _handle;
			}
		}
	}

	internal static int CreateHandle(out IntPtr handle)
	{
		lock (SyncRoot)
		{
			if (_handle == IntPtr.Zero)
			{
				_handle = (IntPtr)0x53455631;
			}
			handle = _handle;
			return Ok;
		}
	}

	internal static int DestroyHandle()
	{
		lock (SyncRoot)
		{
			_handle = IntPtr.Zero;
			Processes.Clear();
			return Ok;
		}
	}

	/// <summary>
	/// 注册一个流程并分配流程 ID。原厂由原生侧分配，这里用递增计数保持唯一。
	/// </summary>
	internal static int AddProcess(string displayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO processInfo)
	{
		lock (SyncRoot)
		{
			uint id = _nextProcessId++;
			Processes[id] = displayName ?? string.Empty;
			processInfo.nProcID = id;
			processInfo.strProcName = Fill(displayName, 64);
			processInfo.strProcGUID = Fill(Guid.NewGuid().ToString("N"), 256);
			processInfo.nInitErrorCode = 0;
			processInfo.nReserved = new uint[4];
			return Ok;
		}
	}

	internal static int RemoveProcess(uint processId)
	{
		lock (SyncRoot)
		{
			Processes.Remove(processId);
			return Ok;
		}
	}

	internal static int NextModuleId(out uint moduleId)
	{
		lock (SyncRoot)
		{
			moduleId = _nextModuleId++;
			return Ok;
		}
	}

	/// <summary>本产品不存在「被其它客户端接管」的场景，固定返回未接管。</summary>
	internal static int GetTakeoverStatus(ref ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO info)
	{
		info.nTakeoverStatus = 0u;
		info.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>平台概要信息：无方案、无密码。</summary>
	internal static int GetPlatformDetailedInfo(ref ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO info)
	{
		info.strSolutionPath = Fill(string.Empty, 780);
		info.strPassWord = Fill(string.Empty, 32);
		info.nReserved = new uint[4];
		return Ok;
	}

	internal static int FillVersionInfo(ref uint year, ref uint month, ref uint day)
	{
		year = 4u;
		month = 4u;
		day = 0u;
		return Ok;
	}

	/// <summary>本产品不启用「平台侧自动加载上次方案」，固定返回不自动加载。</summary>
	internal static int GetAutoLoadSolution(ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO info)
	{
		info.nIfAutoLoad = 0u;
		info.strSolutionPath = Fill(string.Empty, 780);
		info.strPassWord = Fill(string.Empty, 32);
		info.nExecuteStatus = 0u;
		info.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>本产品不使用硬件加密狗，固定上报「无授权狗」。</summary>
	internal static int GetDongleInfo(ref ImvsSdkDefine.IMVS_DONGLE_INFO info)
	{
		info.nDongleStatus = 0;
		info.strDongleType = Fill(string.Empty, 16);
		info.nCameraNum = 0;
		info.nRemainTime = 0;
		info.nDongleSeries = 0;
		info.strDongleSerialNo = Fill(string.Empty, 16);
		info.nSoftLanguage = 0;
		info.nReserved = new uint[3];
		return Ok;
	}

	private static byte[] Fill(string value, int size)
	{
		byte[] array = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return array;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		int copy = Math.Min(bytes.Length, size - 1);
		Array.Copy(bytes, array, copy);
		return array;
	}
}
