using System;
using GateWayFramework;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

public class GlobalCommunicationMgr
{
	public static GlobalCommunication globalCommunication;

	/// <summary>
	/// 通信管理通道是否可用。原厂由 <c>GW-PlatformSDK.dll</c> + <c>GatewayProxy.dll</c> 承载；
	/// 本产品把引擎放进服务端进程、界面只做行式 JSON 客户端，运行时由托管程序集提供，
	/// 不再依赖发布目录里的原生库，因此只要服务端公布了模块 11000 的 <c>GetProxyInitPort</c> 即可用
	/// （端口缺失由 <c>GlobalCommunication</c> 构造里的 <c>int.TryParse</c> 分支显式报错）。
	/// </summary>
	public static bool IsRuntimeAvailable()
	{
		return true;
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
