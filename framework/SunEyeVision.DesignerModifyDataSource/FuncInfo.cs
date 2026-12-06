using System;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SunEyeVision.DesignerModifyDataSource;

public class FuncInfo : InfoBase<MethodInfo>
{
	private object _parameter;

	public object ParameterA
	{
		get
		{
			return _parameter;
		}
		set
		{
			_parameter = value;
		}
	}

	public FuncInfo(object ownerObj, MethodInfo prop, string strDisplayName, string strDataPath, string strValueDisplayName)
		: base(ownerObj, prop, strDisplayName, strDataPath, strValueDisplayName)
	{
	}

	private bool isNum(string strValue)
	{
		if (strValue == "True" || strValue == "False")
		{
			return true;
		}
		string pattern = "^-?\\d+$";
		string pattern2 = "^-?\\d+(\\.\\d+)?$";
		return Regex.IsMatch(strValue, pattern) || Regex.IsMatch(strValue, pattern2);
	}

	private object convertValue(object objValue, string ValueType)
	{
		if (objValue == null)
		{
			return objValue;
		}
		if (objValue.GetType().Name == ValueType)
		{
			return objValue;
		}
		string text = objValue.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!isNum(text))
		{
			return null;
		}
		object result = null;
		switch (ValueType)
		{
		case "Int32":
			result = Convert.ToInt32(text);
			break;
		case "Int16":
			result = Convert.ToInt16(text);
			break;
		case "Int64":
			result = Convert.ToInt64(text);
			break;
		case "UInt64":
			result = Convert.ToUInt64(text);
			break;
		case "UInt32":
			result = Convert.ToUInt32(text);
			break;
		case "UInt16":
			result = Convert.ToUInt16(text);
			break;
		case "Byte":
			result = Convert.ToByte(text);
			break;
		case "SByte":
			result = Convert.ToSByte(text);
			break;
		case "Boolean":
			result = ((!(text == "0") && !(text == "False")) ? ((object)true) : ((object)false));
			break;
		case "Double":
			result = Convert.ToDouble(text);
			break;
		case "Single":
			result = Convert.ToSingle(text);
			break;
		}
		return result;
	}

	public FuncInfo Clone()
	{
		return new FuncInfo(OwnerObjA, TA, DisplayNameA, DataPathA, ValueDisplayNameA)
		{
			ParameterA = ParameterA
		};
	}

	public void InvokeMethodWithParams(params object[] p)
	{
		TA.Invoke(OwnerObjA, p);
	}

	public void InvokeMethod(object paramObj)
	{
		try
		{
			if (OwnerObjA == null)
			{
				throw new Exception("OwnerObjA为null!");
			}
			ParameterInfo[] parameters = TA.GetParameters();
			if (parameters.Length == 0)
			{
				TA.Invoke(OwnerObjA, null);
			}
			else if (parameters.Length == 1)
			{
				TA.Invoke(OwnerObjA, new object[1] { convertValue(paramObj, parameters[0].ParameterType.Name) });
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
