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
		int dongleSeries = mSolutionManager.GetDongleSeries();
		UIVersionControlManagerCS.curDongleSeries = (UIVersionControlManagerCS.DongleSeriesEnum)dongleSeries;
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
