using System.Collections.Generic;

namespace SunEyeVision.DesignerModifyDataSource;

public class GlobalParamInfoHelper : SingletonBase<GlobalParamInfoHelper>
{
	public delegate List<object> GetGlobalParamsListFunc();

	public List<object> GlobalParamsList => GetGlobalParamsList();

	public event GetGlobalParamsListFunc GetGlobalParamsListEvent = null;

	public List<object> GetGlobalParamsList()
	{
		if (GetGlobalParamsListEvent != null)
		{
			return GetGlobalParamsListEvent();
		}
		return null;
	}
}
