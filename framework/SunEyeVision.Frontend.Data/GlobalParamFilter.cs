using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.Frontend.Data;

public class GlobalParamFilter : IGetDataPath, IGetResultValue, IValueType, IOwner, IName
{
	public string FullName = string.Empty;

	public string localDataPath = string.Empty;

	public const string FWFilterBindingPathPrefix = "GlobalParam";

	private string valueType = "GlobalParam";

	private object CurValue;

	public string ValueType
	{
		get
		{
			return valueType;
		}
		set
		{
			valueType = value;
		}
	}

	public object Owner { get; set; }

	public string Name { get; set; }

	public string GetDataPath()
	{
		return localDataPath;
	}

	public string GetDataSourcePath()
	{
		return localDataPath.Substring("GlobalParam".Count());
	}

	public static bool IsFWFilterBindingPath(string strBindingPath)
	{
		return strBindingPath.Contains("GlobalParam");
	}

	public object GetValue(uint excuteCount, int index = -1, Dictionary<string, string> customConfig = null)
	{
		return CurValue;
	}

	public void SetValue(object obj)
	{
		CurValue = obj;
	}

	public void SetOutputFilter()
	{
	}

	public void RemoveOutputFilter()
	{
	}

	public override string ToString()
	{
		return FullName;
	}
}
