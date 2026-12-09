using SunEyeVision.BaseData;

namespace SunEyeVision.UIVersionControlManager;

/// <summary>
/// 版本/加密狗管理器默认实现。
/// <para>
/// 等级以平台推送的加密狗信息为准：<c>SevSolution.MSolutionManager_OnDongleCallBack</c>
/// 收到 <c>IMVS_DONGLE_INFO</c> 后把 <c>nDongleSeries</c> 写入 <c>curDongleSeries</c>。
/// 原件界面层就是用这个等级判断 PRO 能力（FrontendUI.Design.Controls/SubRoot.cs:270：
/// 低于 PRO 时隐藏 SubRootTemplateType/SplitEditor 并禁用 ShowSplitterTipsExtension）。
/// </para>
/// <para>
/// 这里不再把等级强行置为最高级：那会让界面能力与原件不一致（分页布局区域提示、
/// 布局分割样式属性页在低授权机器上本不该出现）。
/// </para>
/// </summary>
internal class DefaultVersionControlManager : IVersionControlManager
{
	private bool isLogin = false;

	public bool IsLogin => isLogin;

	public UIVersionControlManagerCS.DongleSeriesEnum GetSeries()
	{
		return UIVersionControlManagerCS.curDongleSeries;
	}

	public int Login()
	{
		isLogin = true;
		return 0;
	}

	public int Logout()
	{
		isLogin = false;
		return 0;
	}
}
