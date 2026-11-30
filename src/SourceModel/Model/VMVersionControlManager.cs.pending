using SunEyeVision.SourceCommon.VersionControl;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceModel.Model;

internal class VMVersionControlManager : IVersionControlManager
{
	private SolutionManager mSolutionManager;

	public bool IsLogin => true;

	public VMVersionControlManager(SolutionManager mSolutionManager)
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
