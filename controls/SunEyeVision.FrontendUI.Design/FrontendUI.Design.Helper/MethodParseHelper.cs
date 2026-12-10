using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.FrontendUI.Design.Helper;

public class MethodParseHelper : SingletonBase<MethodParseHelper>
{
	private MethodParseHelper()
	{
	}

	private bool isControlMethod(string strDataPath)
	{
		if (string.IsNullOrEmpty(strDataPath))
		{
			return false;
		}
		return strDataPath[0] == '(' && strDataPath.Contains(')');
	}

	private string parseDataPath(string strDataPath)
	{
		if (string.IsNullOrEmpty(strDataPath))
		{
			return "";
		}
		string result = "";
		if (isControlMethod(strDataPath))
		{
			int num = strDataPath.IndexOf(')');
			return strDataPath.Substring(num + 1);
		}
		return result;
	}

	private string getControlName(string strDataPath)
	{
		if (isControlMethod(strDataPath))
		{
			int num = strDataPath.IndexOf(')');
			return strDataPath.Substring(1, num - 1);
		}
		return "";
	}

	private FuncInfo getSingleFuncInfo(string strDataPath)
	{
		if (!isControlMethod(strDataPath))
		{
			return SingletonBase<DesignerDataSourceHelper>.Instance.GetFuncInfoByDataPath(strDataPath)?.Clone();
		}
		FuncInfo controlFuncInfoByDataPath = SingletonBase<DesignerDataSourceHelper>.Instance.GetControlFuncInfoByDataPath(parseDataPath(strDataPath));
		if (controlFuncInfoByDataPath == null)
		{
			return null;
		}
		return new FuncInfo(null, controlFuncInfoByDataPath.TA, controlFuncInfoByDataPath.DisplayNameA, strDataPath, getControlName(strDataPath) + controlFuncInfoByDataPath.ValueDisplayNameA);
	}

	public object GetControlIfControlMethod(string strDataPath, DependencyObject control)
	{
		object result = null;
		string controlName = getControlName(strDataPath);
		if (controlName != "")
		{
			ITextEditBox textEditBox = CommonMethod.FindVisualParent<ITextEditBox>(control);
			FrameworkElement visualChildControlsByType = CommonMethod.GetVisualChildControlsByType<FrameworkElement>(textEditBox as FrameworkElement, controlName);
			result = ((!(visualChildControlsByType is CustomControl customControl)) ? visualChildControlsByType : customControl.Child);
		}
		return result;
	}

	public bool IsControlMethod(string strDataPath)
	{
		if (string.IsNullOrEmpty(strDataPath))
		{
			return false;
		}
		return strDataPath[0] == '(' && strDataPath.Contains(')');
	}

	public List<FuncInfo> GetFuncInfoList(string strDataPath, string strParameter)
	{
		List<FuncInfo> list = new List<FuncInfo>();
		if (string.IsNullOrEmpty(strDataPath))
		{
			return list;
		}
		string[] array = strDataPath.Split(',');
		if (strParameter == null)
		{
			strParameter = "";
		}
		string[] array2 = strParameter.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			FuncInfo singleFuncInfo = getSingleFuncInfo(array[i]);
			if (singleFuncInfo != null)
			{
				singleFuncInfo.ParameterA = array2[i];
				list.Add(singleFuncInfo);
			}
		}
		return list;
	}

	public string GetDataPath(List<FuncInfo> funcList)
	{
		if (funcList == null)
		{
			return "";
		}
		string text = "";
		foreach (FuncInfo func in funcList)
		{
			if (!string.IsNullOrEmpty(func?.DataPathA))
			{
				text = text + func.DataPathA + ",";
			}
		}
		return text.TrimEnd(',');
	}

	public string GetParameter(List<FuncInfo> funcList)
	{
		if (funcList == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < funcList.Count; i++)
		{
			text += funcList[i]?.ParameterA;
			if (i != funcList.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	public List<MothodButtonFuncInfo> GetMothodButtonFuncInfo(string strDataPath, string strParameter, string strMethodType, string strModuleFullName, string strModuleCommand)
	{
		List<MothodButtonFuncInfo> list = new List<MothodButtonFuncInfo>();
		if (string.IsNullOrEmpty(strDataPath))
		{
			return list;
		}
		string[] array = strDataPath.Split(',');
		if (strParameter == null)
		{
			strParameter = "";
		}
		if (strModuleCommand == null)
		{
			strModuleCommand = string.Empty;
		}
		string[] array2 = null;
		if (!string.IsNullOrEmpty(strParameter))
		{
			array2 = strParameter.Split(',');
		}
		string[] array3 = null;
		if (!string.IsNullOrEmpty(strMethodType))
		{
			array3 = strMethodType.Split(',');
		}
		string[] array4 = null;
		if (!string.IsNullOrEmpty(strModuleFullName))
		{
			array4 = strModuleFullName.Split(',');
		}
		string[] array5 = null;
		if (!string.IsNullOrEmpty(strModuleCommand))
		{
			array5 = strModuleCommand.Split(',');
		}
		if (array2 == null || array != null)
		{
		}
		for (int i = 0; i < array.Length; i++)
		{
			FuncInfo singleFuncInfo = getSingleFuncInfo(array[i]);
			if (singleFuncInfo == null)
			{
				continue;
			}
			MothodButtonFuncInfo mothodButtonFuncInfo = new MothodButtonFuncInfo(singleFuncInfo);
			if (mothodButtonFuncInfo != null)
			{
				if (array2 != null && array2.Length > i)
				{
					mothodButtonFuncInfo.ParameterA = array2[i];
				}
				if (array3 != null && array3.Length > i)
				{
					mothodButtonFuncInfo.CurSelectedMethodType = array3[i];
				}
				if (array4 != null && array4.Length > i)
				{
					mothodButtonFuncInfo.CurSelectedModuleFullName = array4[i];
				}
				if (array5 != null && array5.Length > i)
				{
					mothodButtonFuncInfo.CurSelectedModuleCommand = array5[i];
				}
				list.Add(mothodButtonFuncInfo);
			}
		}
		return list;
	}

	public string GetDataPath(List<MothodButtonFuncInfo> funcList)
	{
		if (funcList == null)
		{
			return "";
		}
		string text = "";
		foreach (MothodButtonFuncInfo func in funcList)
		{
			if (!string.IsNullOrEmpty(func?.DataPathA))
			{
				text = text + func.DataPathA + ",";
			}
		}
		return text.TrimEnd(',');
	}

	public string GetParameter(List<MothodButtonFuncInfo> funcList)
	{
		if (funcList == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < funcList.Count; i++)
		{
			text += funcList[i]?.ParameterA;
			if (i != funcList.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	public string GetMethodType(List<MothodButtonFuncInfo> funcList)
	{
		if (funcList == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < funcList.Count; i++)
		{
			text += funcList[i]?.CurSelectedMethodType;
			if (i != funcList.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	public string GetModuleFullName(List<MothodButtonFuncInfo> funcList)
	{
		if (funcList == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < funcList.Count; i++)
		{
			text += funcList[i]?.CurSelectedModuleFullName;
			if (i != funcList.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	public string GetModuleCommand(List<MothodButtonFuncInfo> funcList)
	{
		if (funcList == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < funcList.Count; i++)
		{
			text += funcList[i]?.CurSelectedModuleCommand;
			if (i != funcList.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}
}
