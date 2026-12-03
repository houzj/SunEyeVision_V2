using System;
using System.Linq.Expressions;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 参数项模板
/// </summary>
public class ParamItem
{
	/// <summary>
	/// 参数最大值
	/// </summary>
	public double MaxValue;

	/// <summary>
	/// 参数最小值
	/// </summary>
	public double MinValue;

	/// <summary>
	/// 所属模块参数
	/// </summary>
	public CModuleParamBase RefModuParams { get; set; }

	/// <summary>
	/// 参数名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 参数数值
	/// </summary>
	public string Value
	{
		get
		{
			int num = -536870657;
			string strValue = "";
			num = ServerSDKAPI.IMVS_GetParamValue(CSevObjectBase.mhandle, RefModuParams.ModuleID, Name, ref strValue);
			if (num != 0)
			{
				throw new SevCoreException(num);
			}
			return strValue;
		}
		set
		{
			int num = -536870657;
			num = ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, RefModuParams.ModuleID, Name, value);
			if (num != 0)
			{
				throw new SevCoreException(num);
			}
		}
	}

	/// <summary>
	/// 获取参数默认名称
	/// </summary>
	/// <param name="expression">Lambda表达式 | Lambda Expression</param>
	/// <returns></returns>
	private static string GetObjectName<T>(Expression<Func<T>> expression)
	{
		MemberExpression memberExpression = (MemberExpression)expression.Body;
		return memberExpression.Member.Name;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public ParamItem()
	{
		RefModuParams = new CModuleParamBase();
		Name = GetObjectName(() => this);
		MaxValue = 0.0;
		MinValue = 0.0;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="moduParams">所属模块参数</param>
	/// <param name="paramName">参数名称</param>
	public ParamItem(CModuleParamBase moduParams, string paramName, double maxValue = 0.0, double minValue = 0.0)
	{
		RefModuParams = moduParams;
		Name = paramName;
		MaxValue = maxValue;
		MinValue = minValue;
	}

	/// <summary>
	/// 获取bool类型参数
	/// </summary>
	public bool GetBoolValue()
	{
		string text = Value.ToLower();
		return text == "true";
	}

	/// <summary>
	/// 设置bool类型参数
	/// </summary>
	public void SetBoolValue(bool value)
	{
		Value = (value ? "True" : "False");
	}

	/// <summary>
	/// 获取int类型参数
	/// </summary>
	public int GetIntValue()
	{
		return int.Parse(Value);
	}

	/// <summary>
	/// 设置int类型参数
	/// </summary>
	public void SetIntValue(int value)
	{
		if ((double)value > MaxValue || (double)value < MinValue)
		{
			throw new SevCoreException(-536870130);
		}
		Value = value.ToString();
	}

	/// <summary>
	/// 获取double类型参数
	/// </summary>
	public double GetDoubleValue()
	{
		return double.Parse(Value);
	}

	/// <summary>
	/// 设置double类型参数
	/// </summary>
	public void SetDoubleValue(double value)
	{
		if (value > MaxValue || value < MinValue)
		{
			throw new SevCoreException(-536870130);
		}
		Value = value.ToString();
	}

	/// <summary>
	/// 获取string类型参数
	/// </summary>
	public string GetStringValue()
	{
		return Value;
	}

	/// <summary>
	/// 设置string类型参数
	/// </summary>
	public void SetStringValue(string value)
	{
		Value = value;
	}

	/// <summary>
	/// 获取enum类型参数
	/// </summary>
	public int GetEnumValue()
	{
		return int.Parse(Value);
	}

	/// <summary>
	/// 设置enum类型参数
	/// </summary>
	public void SetEnumValue(int value)
	{
		Value = value.ToString();
	}
}
