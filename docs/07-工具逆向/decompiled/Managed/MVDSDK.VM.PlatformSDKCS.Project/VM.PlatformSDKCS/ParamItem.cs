using System;
using System.Linq.Expressions;

namespace VM.PlatformSDKCS;

public class ParamItem
{
	public double MaxValue;

	public double MinValue;

	public CModuleParamBase RefModuParams { get; set; }

	public string Name { get; set; }

	public string Value
	{
		get
		{
			int num = -536870657;
			string strValue = "";
			num = ServerSDKAPI.IMVS_GetParamValue(CVmObjectBase.mhandle, RefModuParams.ModuleID, Name, ref strValue);
			if (num != 0)
			{
				throw new VmException(num);
			}
			return strValue;
		}
		set
		{
			int num = -536870657;
			num = ServerSDKAPI.IMVS_SetParamValue(CVmObjectBase.mhandle, RefModuParams.ModuleID, Name, value);
			if (num != 0)
			{
				throw new VmException(num);
			}
		}
	}

	private static string GetObjectName<T>(Expression<Func<T>> expression)
	{
		return ((MemberExpression)expression.Body).Member.Name;
	}

	public ParamItem()
	{
		RefModuParams = new CModuleParamBase();
		Name = GetObjectName(() => this);
		MaxValue = 0.0;
		MinValue = 0.0;
	}

	public ParamItem(CModuleParamBase moduParams, string paramName, double maxValue = 0.0, double minValue = 0.0)
	{
		RefModuParams = moduParams;
		Name = paramName;
		MaxValue = maxValue;
		MinValue = minValue;
	}

	public bool GetBoolValue()
	{
		if (!(Value.ToLower() == "true"))
		{
			return false;
		}
		return true;
	}

	public void SetBoolValue(bool value)
	{
		Value = (value ? "True" : "False");
	}

	public int GetIntValue()
	{
		return int.Parse(Value);
	}

	public void SetIntValue(int value)
	{
		if ((double)value > MaxValue || (double)value < MinValue)
		{
			throw new VmException(-536870130);
		}
		Value = value.ToString();
	}

	public double GetDoubleValue()
	{
		return double.Parse(Value);
	}

	public void SetDoubleValue(double value)
	{
		if (value > MaxValue || value < MinValue)
		{
			throw new VmException(-536870130);
		}
		Value = value.ToString();
	}

	public string GetStringValue()
	{
		return Value;
	}

	public void SetStringValue(string value)
	{
		Value = value;
	}

	public int GetEnumValue()
	{
		return int.Parse(Value);
	}

	public void SetEnumValue(int value)
	{
		Value = value.ToString();
	}
}
