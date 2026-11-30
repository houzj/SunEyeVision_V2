using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.BaseData;

namespace SunEyeVision.SourceCommon.VersionControl;

internal class DefaultVersionControlManager : IVersionControlManager
{
	public const string VersionControl_lib = ".\\VersionControl.dll";

	private bool isLogin = false;

	public bool IsLogin => isLogin;

	[DllImport(".\\VersionControl.dll")]
	public static extern int HelloWorld();

	[DllImport(".\\VersionControl.dll")]
	public static extern int GetDongleSeries(ref int dongleSeries);

	[DllImport(".\\VersionControl.dll")]
	public static extern int LoginDongle();

	public UIVersionControlManagerCS.DongleSeriesEnum GetSeries()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		int num = -536870657;
		int dongleSeries = -1;
		num = GetDongleSeries(ref dongleSeries);
		if (num != 0)
		{
			VmExceptionBase val = new VmExceptionBase(num, "UIDongleGetSeriesFail");
			throw val;
		}
		UIVersionControlManagerCS.curDongleSeries = (UIVersionControlManagerCS.DongleSeriesEnum)dongleSeries;
		return UIVersionControlManagerCS.curDongleSeries;
	}

	public int Login()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		int num = -536870657;
		num = LoginDongle();
		if (num != 0)
		{
			VmExceptionBase val = new VmExceptionBase(num, "UIDongleLoginFail");
			throw val;
		}
		isLogin = true;
		return num;
	}

	public int Logout()
	{
		return -536870657;
	}
}
