using SunEyeVision.VersionControl;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

internal class SevVersionControlManager : IVersionControlManager
{
	private SolutionManager mSolutionManager;

	public bool IsLogin => true;

	public SevVersionControlManager(SolutionManager mSolutionManager)
	{
		this.mSolutionManager = mSolutionManager;
	}

	UIVersionControlManagerCS.DongleSeriesEnum IVersionControlManager.GetSeries()
	{
		// 等级以平台推送的加密狗信息为准（SevSolution.MSolutionManager_OnDongleCallBack 里的
		// IMVS_DONGLE_INFO.nDongleSeries）。原件界面层就是用这个等级判断 PRO 能力：
		// FrontendUI.Design.Controls/SubRoot.cs:270 用它决定是否隐藏 SubRootTemplateType/SplitEditor
		// 并禁用 ShowSplitterTipsExtension（「分页布局区域」提示）。
		// 这里不再回查 SolutionManager.GetDongleSeries()：该原生接口在本产品后端恒返回 MaxLevel，
		// 会把推送等级覆盖成 PRO 以上，导致界面能力与原件不一致。
		return UIVersionControlManagerCS.curDongleSeries;
	}

	int IVersionControlManager.Login()
	{
		return 0;
	}

	int IVersionControlManager.Logout()
	{
		return 0;
	}
}
