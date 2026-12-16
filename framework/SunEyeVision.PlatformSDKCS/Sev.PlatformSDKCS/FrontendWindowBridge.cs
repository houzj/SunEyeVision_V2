using System;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 前端窗口门面的解耦 seam（原厂 CClientManager 的 <c>+0x2398</c> 函数指针槽机制）。
///
/// 原厂形态：SDK 层只持有函数指针，主窗口/前端窗口由 UI 层实现并注册进来；
/// 本仓库同样保持这个方向——本文件在 framework/SunEyeVision.PlatformSDKCS，
/// 实现方在 controls/SunEyeVision.FrontendUI.WPF，framework 不引用 controls。
/// UI 层在初始化时调用 <see cref="Bind"/> 注入本仓现成方法；未注入的槽位由门面
/// 返回原厂"不支持/无效句柄"码，不伪造成功。
///
/// 证据：
/// - 05226/05227/05228/05229/05230、05268~05272 的函数体都先按 handle 查表，
///   查不到或 handle==0 直接返回 <c>0xE0000006</c>；
/// - 04896_180614f90 (ShowVisionMaster)：nShowType>1 返回 <c>0xE0000001</c>；
/// - 04977_1806298c0 (ScreenFrontedWnd)：父句柄或路径为空返回 <c>0xE000000A</c>。
/// </summary>
public static class FrontendWindowBridge
{
	/// <summary>原厂未注入/无效句柄码（05226 等入口大量出现）。</summary>
	public const int NotSupported = unchecked((int)0xE0000006);

	/// <summary>原厂参数非法码（04896：nShowType &gt; 1）。</summary>
	public const int InvalidParam = unchecked((int)0xE0000001);

	/// <summary>原厂父窗口句柄或路径为空码（04977）。</summary>
	public const int InvalidParentOrPath = unchecked((int)0xE000000A);

	// 委托槽签名只用 BCL 类型（IntPtr/uint/string）+ 本程序集内的 PF 结构，
	// 不把 WPF 类型泄漏到 framework 层。

	/// <summary>启动主窗口（05226 StartVisionMaster，_U 变体同一槽）。</summary>
	public delegate int StartVisionMasterDelegate(IntPtr handle, string strPlatformPath, uint nWaitTime);

	/// <summary>关闭主窗口（05227 CloseVisionMaster → FUN_180614ba0）。</summary>
	public delegate int CloseVisionMasterDelegate(IntPtr handle);

	/// <summary>显示/隐藏主窗口（05228 ShowVisionMaster → FUN_180614f90）。</summary>
	public delegate int ShowVisionMasterDelegate(IntPtr handle, uint nShowType);

	/// <summary>显示模块界面并返回窗口句柄（05229 ShowModuleInterface）。</summary>
	public delegate IntPtr ShowModuleInterfaceDelegate(IntPtr handle, uint nModuleID);

	/// <summary>查询主窗口显示状态（05230 GetVisionMasterShowStatus）。</summary>
	public delegate int GetVisionMasterShowStatusDelegate(IntPtr handle, out uint pnShowStatus);

	/// <summary>把前端窗口嵌入父窗口（05268/05269 Attach/UnAttachFrontedWnd）。</summary>
	public delegate int AttachFrontedWndDelegate(IntPtr handle, IntPtr hParentWnd);

	/// <summary>批量嵌入/解除子前端窗口（05270/05271 Attach/UnAttachSonFrontedWnds）。</summary>
	public delegate int AttachSonFrontedWndsDelegate(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_FRONTEDWND_HANDLE_LIST pstParentWndHandle);

	/// <summary>前端窗口挂到父窗口并带路径（05272 ScreenFrontedWnd）。</summary>
	public delegate int ScreenFrontedWndDelegate(IntPtr handle, IntPtr pParentWndHandle, string strPath);

	// ---- 函数指针槽（对应原厂对象 +0x2398 起的槽位） ----

	/// <summary>StartVisionMaster / StartVisionMaster_U 共用槽。</summary>
	public static StartVisionMasterDelegate StartFunc;

	/// <summary>CloseVisionMaster 槽。</summary>
	public static CloseVisionMasterDelegate CloseFunc;

	/// <summary>ShowVisionMaster 槽。</summary>
	public static ShowVisionMasterDelegate ShowFunc;

	/// <summary>ShowModuleInterface 槽。</summary>
	public static ShowModuleInterfaceDelegate ShowModuleFunc;

	/// <summary>GetVisionMasterShowStatus 槽。</summary>
	public static GetVisionMasterShowStatusDelegate GetStatusFunc;

	/// <summary>AttachFrontedWnd 槽。</summary>
	public static AttachFrontedWndDelegate AttachFrontedWndFunc;

	/// <summary>UnAttachFrontedWnd 槽。</summary>
	public static AttachFrontedWndDelegate UnAttachFrontedWndFunc;

	/// <summary>AttachSonFrontedWnds 槽。</summary>
	public static AttachSonFrontedWndsDelegate AttachSonFrontedWndsFunc;

	/// <summary>UnAttachSonFrontedWnds 槽。</summary>
	public static AttachSonFrontedWndsDelegate UnAttachSonFrontedWndsFunc;

	/// <summary>ScreenFrontedWnd 槽。</summary>
	public static ScreenFrontedWndDelegate ScreenFunc;

	private static bool _isBound;

	/// <summary>UI 层是否已经注入实现；false 时门面一律返回 <see cref="NotSupported"/>。</summary>
	public static bool IsBound
	{
		get { return _isBound; }
	}

	/// <summary>
	/// 由 controls 层一次性注入全部槽位。重复调用只覆盖槽位，可安全用于模块初始化与显式 Init。
	/// </summary>
	public static void Bind(
		StartVisionMasterDelegate start,
		CloseVisionMasterDelegate close,
		ShowVisionMasterDelegate show,
		ShowModuleInterfaceDelegate showModule,
		GetVisionMasterShowStatusDelegate getStatus,
		AttachFrontedWndDelegate attachFrontedWnd,
		AttachFrontedWndDelegate unattachFrontedWnd,
		AttachSonFrontedWndsDelegate attachSonFrontedWnds,
		AttachSonFrontedWndsDelegate unattachSonFrontedWnds,
		ScreenFrontedWndDelegate screenFrontedWnd)
	{
		StartFunc = start;
		CloseFunc = close;
		ShowFunc = show;
		ShowModuleFunc = showModule;
		GetStatusFunc = getStatus;
		AttachFrontedWndFunc = attachFrontedWnd;
		UnAttachFrontedWndFunc = unattachFrontedWnd;
		AttachSonFrontedWndsFunc = attachSonFrontedWnds;
		UnAttachSonFrontedWndsFunc = unattachSonFrontedWnds;
		ScreenFunc = screenFrontedWnd;
		_isBound = true;
	}
}
