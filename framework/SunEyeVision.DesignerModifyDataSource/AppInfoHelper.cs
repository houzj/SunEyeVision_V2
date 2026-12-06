using System.Collections.Generic;

namespace SunEyeVision.DesignerModifyDataSource;

public class AppInfoHelper : SingletonBase<AppInfoHelper>
{
	public delegate List<object> GetAppListFunc();

	public List<object> AppList => GetAppList();

	public event GetAppListFunc GetAppListEvent = null;

	public List<object> GetAppList()
	{
		if (GetAppListEvent != null)
		{
			return GetAppListEvent();
		}
		return null;
	}
}
