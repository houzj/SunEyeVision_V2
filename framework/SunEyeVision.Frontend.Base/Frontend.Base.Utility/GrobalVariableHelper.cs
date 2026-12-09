// 原厂 Frontend.Base.Utility.GrobalVariableHelper（运行界面控件 Label/StringParamControl 等按此类型取全局变量）。
// 来源：IL 引用证据 [Frontend.Base]Frontend.Base.Utility.GrobalVariableHelper；实现与设计器侧同名类一致。
using System;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.Core;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Frontend.Base.Utility;

public static class GrobalVariableHelper
{
	private static VariableManager _globalVariableManager;

	public static VariableManager GlobalVariableManager
	{
		get
		{
			if (_globalVariableManager == null)
			{
				ISevModule globalVarModule = SevModuleExtern.GetGlobalVarModule();
				if (globalVarModule != null)
				{
					_globalVariableManager = new VariableManager(globalVarModule);
				}
			}
			return _globalVariableManager;
		}
	}

	public static string[] GetArrayGlobalVar(string varName)
	{
		string[] result = null;
		if (GlobalVariableManager == null)
		{
			return result;
		}
		try
		{
			result = GlobalVariableManager.GetVarBaseTypeValue(varName);
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
			return result;
		}
		return result;
	}

	public static string[] GetArrayLocalVar(ISevModule localVarModule, string varName)
	{
		string[] result = null;
		VariableManager variableManager = null;
		try
		{
			variableManager = new VariableManager(localVarModule);
			result = variableManager.GetVarBaseTypeValue(varName);
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
			return result;
		}
		finally
		{
			if (variableManager != null)
			{
				variableManager = null;
			}
		}
		return result;
	}

	public static string GetArray2StringGloabalVar(string strVarName)
	{
		strVarName = DataSourceHelper.RemoveExternParentheses(strVarName);
		string empty = string.Empty;
		if (GlobalVariableManager == null)
		{
			return empty;
		}
		try
		{
			string[] varBaseTypeValue = GlobalVariableManager.GetVarBaseTypeValue(strVarName);
			if (varBaseTypeValue == null)
			{
				return empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = varBaseTypeValue;
			foreach (string value in array)
			{
				if (!string.IsNullOrWhiteSpace(value))
				{
					stringBuilder.Append(value).Append(";");
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
			return empty;
		}
	}

	public static string GetArray2StringLocalVar(ISevModule localVarModule, string strVarName)
	{
		strVarName = DataSourceHelper.RemoveExternParentheses(strVarName);
		string result = string.Empty;
		VariableManager variableManager = null;
		try
		{
			variableManager = new VariableManager(localVarModule);
			string[] varBaseTypeValue = variableManager.GetVarBaseTypeValue(strVarName);
			if (varBaseTypeValue == null)
			{
				return result;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = varBaseTypeValue;
			foreach (string value in array)
			{
				if (!string.IsNullOrWhiteSpace(value))
				{
					stringBuilder.Append(value).Append(";");
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			result = stringBuilder.ToString();
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		finally
		{
			if (variableManager != null)
			{
				variableManager = null;
			}
		}
		return result;
	}

	public static string GetGlobalVar(string strParam)
	{
		SevModule globalVarModule = SevModuleExtern.GetGlobalVarModule();
		if (globalVarModule == null)
		{
			throw new InvalidOperationException("未找到全局变量模块，无法读取全局变量：" + strParam);
		}
		return GetGlobalVar(globalVarModule.ID, strParam);
	}

	public static void SetGlobalVar(string strParam, string strVal)
	{
		SevModule globalVarModule = SevModuleExtern.GetGlobalVarModule();
		if (globalVarModule == null)
		{
			throw new InvalidOperationException("未找到全局变量模块，无法写入全局变量：" + strParam);
		}
		SetGlobalVar(globalVarModule.ID, strParam, strVal);
	}

	public static void SetGlobalVar(uint moduleID, string strParam, string strVal)
	{
		strParam = DataSourceHelper.RemoveExternParentheses(strParam);
		string text = "GlobalScipt-" + strParam;
		int num = 0;
		num = ((Encoding.UTF8.GetByteCount(strVal) <= 256) ? ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, moduleID, text, strVal) : ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(moduleID, text, StringUtil.UTF8GetBytesPadZero(strVal)));
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public static string GetGlobalVar(uint moduleID, string strParam)
	{
		strParam = DataSourceHelper.RemoveExternParentheses(strParam);
		string text = "";
		string paramName = "GlobalScipt-" + strParam;
		byte[] data = new byte[0];
		int binaryData = GetBinaryData(moduleID, paramName, ref data);
		if (binaryData != 0)
		{
			SevCoreException ex = new SevCoreException(binaryData);
			throw ex;
		}
		return StringUtil.UTF8GetString(data);
	}

	private static int GetBinaryData(uint moduleId, string paramName, ref byte[] data, uint recvTimeOut = 3000u)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256)
		};
		int num = ServerSDKAPI.IMVS_GetBinaryLength(CSevObjectBase.mhandle, moduleId, ref strValue, recvTimeOut);
		if (num != 0)
		{
			return num;
		}
		if (strValue.nBinaryLength == 0)
		{
			return 0;
		}
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256),
			nBinaryDataMallocSize = strValue.nBinaryLength,
			nBinaryLength = strValue.nBinaryLength
		};
		data = new byte[strValue.nBinaryLength];
		GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			strValue2.pBinaryData = gCHandle.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_GetBinaryData(CSevObjectBase.mhandle, moduleId, ref strValue2, recvTimeOut);
			if (num != 0)
			{
				data = null;
				return num;
			}
			gCHandle.Free();
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
		return 0;
	}
}
