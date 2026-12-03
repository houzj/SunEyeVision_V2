using System;
using System.IO;
using GateWayFramework;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

public class GlobalCommunicationMgr
{
	public static GlobalCommunication globalCommunication;

	/// <summary>
	/// 通信管理运行时是否可用。
	/// 原厂通信管理由网关代理承载：模块参数 <c>GetProxyInitPort</c> 由服务端通信模块提供，
	/// 界面初始化再调用 <c>GW-PlatformSDK.dll</c> 的 GW_PF_Init、<c>GatewayProxy.dll</c> 的 GP_Init
	/// （原件 GlobalCommunication.xaml.cs:592-657、MainArea.xaml.cs:381-397）。
	/// 本产品尚未接入网关运行时，两个原生库都不在发布目录，缺库时直接给出明确提示，
	/// 不创建通信模块、不打开窗口（否则会在 GlobalCommunication 构造里抛「参数错误」）。
	/// </summary>
	public static bool IsRuntimeAvailable()
	{
		string dir = AppDomain.CurrentDomain.BaseDirectory;
		return File.Exists(Path.Combine(dir, "GW-PlatformSDK.dll"))
			&& File.Exists(Path.Combine(dir, "GatewayProxy.dll"));
	}

	/// <summary>
	/// 对象锁
	/// </summary>
	private object _lock = new object();

	private static readonly GlobalCommunicationMgr instance;

	private bool isGet = false;

	private bool isOpen = false;

	/// <summary>
	/// 模块ID
	/// </summary>
	public int ModuleID { get; set; }

	public bool IsGet
	{
		get
		{
			return isGet;
		}
		set
		{
			isGet = value;
		}
	}

	public bool IsOpen
	{
		get
		{
			return isOpen;
		}
		set
		{
			isOpen = value;
			TitleMenueItemData.Instance.SetMsgShow(value);
		}
	}

	public static GlobalCommunicationMgr Instance => instance;

	static GlobalCommunicationMgr()
	{
		globalCommunication = null;
		instance = new GlobalCommunicationMgr();
	}

	/// <summary>
	/// 获取底层模块的数据
	/// </summary>
	public void GetData()
	{
		TitleMenueItemData.Instance.GetAllParams();
		ResetParamStateFlag();
	}

	/// <summary>
	/// 关闭通信网关，关闭方案，清空设备，网关sdk反初始化
	/// </summary>
	public int CloseComm()
	{
		int num = 0;
		return TitleMenueItemData.Instance.CloseComm();
	}

	/// <summary>
	/// 清空界面设备,仅限于清楚界面的数据
	/// </summary>
	public void ClearAll()
	{
		TitleMenueItemData.Instance.ClearAll();
	}

	/// <summary>
	/// 复位参数修改状态标志
	/// </summary>
	public void ResetParamStateFlag()
	{
		TitleMenueItemData.Instance.ResetParamFlag();
	}
}
