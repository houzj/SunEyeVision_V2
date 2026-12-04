using SunEyeVision.BaseData;

namespace SunEyeVision.UIVersionControlManager;

/// <summary>
/// 版本/加密狗管理器默认实现。
/// <para>
/// 本产品不接加密狗，也不链接原厂 <c>VersionControl.dll</c>（该库的
/// HelloWorld / GetDongleSeries / LoginDongle 三个导出已不再调用）。
/// 等级按「不做限制」处理：登录恒成功、系列恒为最高级。
/// </para>
/// <para>
/// 平台后端可用时，<c>UIVersionControlManagerCS.VersionControlManager</c> 会被
/// <c>SevVersionControlManager</c> 覆盖，改由平台回读真实等级；本实现只是兜底。
/// </para>
/// </summary>
internal class DefaultVersionControlManager : IVersionControlManager
{
	private bool isLogin = false;

	public bool IsLogin => isLogin;

	public UIVersionControlManagerCS.DongleSeriesEnum GetSeries()
	{
		UIVersionControlManagerCS.curDongleSeries = UIVersionControlManagerCS.MaxLevel;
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
